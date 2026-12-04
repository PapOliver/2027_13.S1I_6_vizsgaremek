<?php

namespace App\Models;

// use Illuminate\Contracts\Auth\MustVerifyEmail;
use Database\Factories\UserFactory;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Foundation\Auth\User as Authenticatable;
use Illuminate\Notifications\Notifiable;

class User extends Authenticatable
{
    /** @use HasFactory<UserFactory> */
    use HasFactory, Notifiable;

    protected $table = 'vendeg';

    public $timestamps = false;

    /**
     * The attributes that are mass assignable.
     *
     * @var list<string>
     */
    protected $fillable = [
        'jogId',
        'vNev',
        'vEmail',
        'vJelszo',
        'vLakcim',
        'vSzulDat',
        'vTelSzam',
        'kartyaId',
        'foglalasId',
        'vSzemelyi',
    ];

    /**
     * The attributes that should be hidden for serialization.
     *
     * @var list<string>
     */
    protected $hidden = [
        'vJelszo',
        'remember_token',
    ];

    /**
     * Get the attributes that should be cast.
     *
     * @return array<string, string>
     */
    protected function casts(): array
    {
        return [
            'vJelszo' => 'hashed',
            'vSzulDat' => 'date',
        ];
    }

    public function getAuthPasswordName()
    {
        return 'vJelszo';
    }


}

