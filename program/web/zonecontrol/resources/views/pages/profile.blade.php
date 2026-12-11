@extends('layouts.app')
@section('title', '| ' . auth()->user()->vNev)


@section('content')
@include('includes.head')

<style>
:root {
    --bs-primary: #3f706b;
    --bs-primary-rgb: 63, 112, 107;
    --bs-body-color: #60706c;
    --bs-body-color-rgb: 96, 112, 108;
    --bs-body-bg: #fbfcfb;
    --bs-body-bg-rgb: 251, 252, 251;
    --bs-secondary-color: #9da9a5;
    --bs-border-color: #e8eeec;
    --bs-secondary-bg: #f8faf9;
    --bs-tertiary-bg: #fbfcfb;
}
.btn-primary {
    --bs-btn-color: var(--bs-white);
    --bs-btn-bg: var(--bs-primary);
    --bs-btn-border-color: var(--bs-primary);
    --bs-btn-hover-color: var(--bs-white);
    --bs-btn-hover-bg: var(--bs-primary);
    --bs-btn-hover-border-color: var(--bs-primary);
    --bs-btn-active-bg: var(--bs-primary);
    --bs-btn-active-border-color: var(--bs-primary);
}
</style>
    <div class="row">
        <div class="col-12 col-md-6">
            <h1>Saját profil</h1>
            <div class="card">
                <div class="card-body">
                    <h2 class="card-text">Név: {{ auth()->user()->vNev }}</h2>
                </div>
                <ul class="list-group list-group-flush">
                    <li class="list-group-item">Email: {{ auth()->user()->vEmail }}</li>
                    <li class="list-group-item">Lakcím: {{ auth()->user()->vLakcim }}</li>
                    <li class="list-group-item">Születési dátum: {{ auth()->user()->vSzulDat->format('Y-m-d') }}</li>
                    <li class="list-group-item">Telefonszám: {{ auth()->user()->vTelSzam }}</li>
                </ul>

            </div>
            <div class="col-12 col-md-6">
                <h3>Jelszó változtatás</h3>
                @if ($errors->any())
                    <div class="alert alert-danger">
                        <ul>
                            @foreach ($errors->all() as $error)
                                <li>{{ $error }}</li>
                            @endforeach
                        </ul>
                    </div>
                @endif
                @if (session('success'))
                    <div class="alert alert-success">
                        {{ session('success') }}
                    </div> 
                @endif
                <form action="/profile/change-password" method="POST">
                    @csrf

                    <div class="form-group mb-3">
                        <label for="current_password" class="form-label">Jelenlegi Jelszó</label>
                        <input type="password" class="form-control py-2" id="current_password" name="current_password" required>
                    </div>

                    <div class="form-group mb-3">
                        <label for="new_password" class="form-label">Új Jelszó</label>
                        <input type="password" class="form-control py-2" id="new_password" name="new_password" required>
                    </div>
                    <div class="form-group mb-3">
                        <label for="new_password_confirmation" class="form-label">Új Jelszó Megerősítése</label>
                        <input type="password" class="form-control py-2" id="new_password_confirmation" name="new_password_confirmation" required>
                    </div>
                    <button type="submit" class="btn btn-primary">Jelszó Megváltoztatása</button>
    
                </form>
            </div>
        </div>    
    </div>



    <div class="row">
        <div class="col-12 col-md-6">
            <P>Eddigi foglalások</P>
    
            <ul>
                @forelse ($foglalasok as $foglalas)
                    <li>{{ $foglalas->nev }}</li>
                @empty
                    <li>Nincs foglalás.</li>
                @endforelse
            </ul>
        </div>
    </div>
@endsection