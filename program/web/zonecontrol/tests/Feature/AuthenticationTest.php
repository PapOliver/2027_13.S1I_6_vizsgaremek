<?php

namespace Tests\Feature;

use App\Models\User;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Auth;
use Illuminate\Support\Facades\Hash;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;
use Tests\TestCase;

class AuthenticationTest extends TestCase
{
    use RefreshDatabase;

    protected function setUp(): void
    {
        parent::setUp();

        if (!Schema::hasTable('vendeg')) {
            Schema::create('vendeg', function (Blueprint $table) {
                $table->increments('id');
                $table->unsignedInteger('jogId')->nullable();
                $table->string('vNev');
                $table->string('vEmail')->unique();
                $table->string('vJelszo');
                $table->string('vLakcim');
                $table->date('vSzulDat');
                $table->string('vTelSzam');
                $table->unsignedInteger('kartyaId')->nullable();
                $table->unsignedInteger('foglalasId')->nullable();
                $table->string('vSzemelyi')->nullable();
                $table->rememberToken();
            });
        }
    }

    public function test_registration(): void
    {
        $response = $this->post(route('register'), [
            'vNev' => 'Teszt Elek',
            'vEmail' => 'teszt@example.com',
            'vLakcim' => 'Teszt utca 1.',
            'vSzulDat' => '1990-01-01',
            'vTelSzam' => '+3612345678',
            'password' => 'secure-password',
            'password_confirmation' => 'secure-password',
        ]);

        $user = User::where('vEmail', 'teszt@example.com')->firstOrFail();

        $this->assertTrue(Hash::check('secure-password', $user->vJelszo));
        $this->assertNotSame('secure-password', $user->vJelszo);
        $this->assertSame('Teszt Elek', $user->vNev);
        $this->assertNull($user->vSzemelyi);
        $this->assertNull($user->kartyaId);
        $this->assertNull($user->foglalasId);
        $this->assertAuthenticatedAs($user);
        $response->assertRedirect('/');
    }

    public function test_profile_displays_the_authenticated_users_details(): void
    {
        $user = User::factory()->create([
            'vNev' => 'Teszt Elek',
            'vEmail' => 'teszt@example.com',
            'vLakcim' => 'Teszt utca 1.',
            'vSzulDat' => '1990-01-01',
            'vTelSzam' => '+3612345678',
            'vSzemelyi' => '123456AB',
        ]);

        $this->actingAs($user)
            ->get('/profil')
            ->assertOk()
            ->assertSeeText([
                'Teszt Elek',
                'Email: teszt@example.com',
                'Address: Teszt utca 1.',
                'Date of birth: 1990-01-01',
                'Phone number: +3612345678',
            ]);

        $this->actingAs($user)->get('/profile')->assertOk();
    }

    public function test_login(): void
    {
        $user = User::factory()->create([
            'vEmail' => 'teszt@example.com',
            'vJelszo' => Hash::make('secure-password'),
        ]);

        $response = $this->post(route('login'), [
            'vEmail' => $user->vEmail,
            'password' => 'secure-password',
        ]);

        $this->assertAuthenticatedAs($user);
        $response->assertRedirect('/');
    }

    public function test_login_rejects(): void
    {
        $response = $this->post(route('login'), [
            'vEmail' => 'unknown@example.com',
            'password' => 'secure-password',
        ]);

        $this->assertGuest();
        $response->assertSessionHasErrors('vEmail');
        $this->assertFalse(Auth::check());
    }

    public function test_login_failure(): void
    {
        User::factory()->create([
            'vEmail' => 'teszt@example.com',
            'vJelszo' => Hash::make('correct-password'),
        ]);

        $response = $this->post(route('login'), [
            'vEmail' => 'teszt@example.com',
            'password' => 'wrong-password',
        ]);

        $this->assertGuest();
        $response->assertSessionHasErrors('vEmail');
    }
}
