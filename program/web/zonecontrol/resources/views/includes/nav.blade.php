<nav class="navbar navbar-expand-lg bg-body-tertiary">
  <div class="container-fluid">
    <a class="navbar-brand" href="#"></a>
    <button class="navbar-toggler" type="button" data-bs-toggle="collapse" data-bs-target="#navbarSupportedContent" aria-controls="navbarSupportedContent" aria-expanded="false" aria-label="Toggle navigation">
      <span class="navbar-toggler-icon"></span>
    </button>
    <div class="collapse navbar-collapse" id="navbarSupportedContent">
      <ul class="navbar-nav me-auto mb-2 mb-lg-0">
        @auth

          <li class="nav-item ms-lg-auto">
            <a href="{{ route('profile') }}" class="nav-link">Profil</a>
          </li>
          <li class="nav-item ms-lg-auto">
            <span class="nav-link">Szállodák</span>
          </li>
          <li class="nav-item ms-lg-auto">
            <span class="nav-link">Kedvenceim</span>
          </li>
          <li class="nav-item ms-lg-auto">
              <span class="nav-link">Foglalásaim</span>
          </li>
          

          <li class="nav-item ms-lg-auto">
            <a class="nav-link" href="/home" onclick="event.preventDefault(); document.getElementById('logout-form').submit();">Kijelentezés</a>
            <form id="logout-form" action="/logout" method="POST" >
              @csrf
            </form>
          </li>
          
        @else

        <li class="nav-item ms-lg-auto">
          <a class="nav-link" href="/login" >Bejelentkezés</a>
          <form id="login-form" action="/login" method="POST" >
            @csrf
          </form>
        </li>

        <li class="nav-item ms-lg-auto">
          <a class="nav-link" href="/register" >Regisztráció</a>
          <form id="register-form" action="/register" method="POST" >
            @csrf
          </form>
        </li>

        @endauth

      </ul>
    </div>
  </div>
</nav>