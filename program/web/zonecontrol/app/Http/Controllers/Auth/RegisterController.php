<?php

namespace App\Http\Controllers\Auth;

use App\Http\Controllers\Controller;
use App\Models\User;
use Illuminate\Foundation\Auth\RegistersUsers;
use Illuminate\Support\Facades\Hash;
use Illuminate\Support\Facades\Validator;

class RegisterController extends Controller
{
    /*
    |--------------------------------------------------------------------------
    | Register Controller
    |--------------------------------------------------------------------------
    |
    | This controller handles the registration of new users as well as their
    | validation and creation. By default this controller uses a trait to
    | provide this functionality without requiring any additional code.
    |
    */

    use RegistersUsers;

    /**
     * Where to redirect users after registration.
     *
     * @var string
     */
    protected $redirectTo = '/';

    /**
     * Create a new controller instance.
     *
     * @return void
     */
    public function __construct()
    {
        $this->middleware('guest');
    }

    /**
     * Get a validator for an incoming registration request.
     *
     * @return \Illuminate\Contracts\Validation\Validator
     */
    protected function validator(array $data)
    {
        return Validator::make($data, [
            'vNev' => ['required', 'string', 'max:255'],
            'vEmail' => ['required', 'string', 'email', 'max:255', 'unique:vendeg,vEmail'],
            'vLakcim' => ['required', 'string', 'max:255'],
            'vSzulDat' => ['required', 'date', 'before:today'],
            'vTelSzam' => ['required', 'string', 'max:50'],
            'vSzemelyi' => ['nullable', 'string', 'max:50'],
            'password' => ['required', 'string', 'min:8', 'confirmed'],
        ]);
    }

    /**
     * Create a new user instance after a valid registration.
     *
     * @return User
     */
    protected function create(array $data)
    {
        return User::create([
            'jogId' => null,
            'vNev' => $data['vNev'],
            'vEmail' => $data['vEmail'],
            'vJelszo' => Hash::make($data['password']),
            'vLakcim' => $data['vLakcim'],
            'vSzulDat' => $data['vSzulDat'],
            'vTelSzam' => $data['vTelSzam'],
            'kartyaId' => null,
            'foglalasId' => null,
            'vSzemelyi' => $data['vSzemelyi'] ?? null,
        ]);
    }
}
