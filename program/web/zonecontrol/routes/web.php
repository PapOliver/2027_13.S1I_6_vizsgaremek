<?php

    use Illuminate\Support\Facades\Route;
    use App\Http\Controllers\TestController;
    use App\Http\Controllers\UserController;

    /*
   Route::get('/', function () {
        return view('welcome');
    }); */

    Route::get('/', [TestController::class, 'main']);
    Route::get('/profile', function () { return view('pages.profile'); })->middleware('auth')->name('profile');
    Route::get('/home', function () { return view('pages.main'); })->middleware('auth')->name('main');
    Route::get('/favorites', function () { return view('pages.favorites'); })->middleware('auth')->name('favorites');
    Route::get('/bookings', function () { return view('pages.bookings'); })->middleware('auth')->name('bookings');
    //Route::get('/profile', [UserController::class, 'foglalasok'])->middleware('auth')->name('profile');
    Auth::routes();