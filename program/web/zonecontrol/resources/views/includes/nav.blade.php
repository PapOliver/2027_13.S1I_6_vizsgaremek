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


<nav class="navbar navbar-expand-lg bg-body-tertiary">
  <div class="container-fluid">
    <a class="navbar-brand" href="#"></a>
    <button class="navbar-toggler" type="button" data-bs-toggle="collapse" data-bs-target="#navbarSupportedContent" aria-controls="navbarSupportedContent" aria-expanded="false" aria-label="Toggle navigation">
      <span class="navbar-toggler-icon"></span>
    </button>
    <div class="collapse navbar-collapse" id="navbarSupportedContent">
      <div class="ms-auto d-flex align-items-center gap-3 text-body-secondary small">
        <ul class="navbar-nav me-auto mb-2 mb-lg-0">
          @auth
            <li class="nav-item ms-lg-auto">
              <a class="btn btn-outline-secondary btn-sm">Szállodák</a>
            </li>
            <li class="nav-item ms-lg-auto">
              <a class="btn btn-outline-secondary btn-sm">Kedvenceim</a>
            </li>
            <li class="nav-item ms-lg-auto">
                <a class="btn btn-outline-secondary btn-sm">Foglalásaim</a>
            </li>
            <li class="nav-item ms-lg-auto">
              <a class="btn btn-outline-secondary btn-sm" href="/home" onclick="event.preventDefault(); document.getElementById('logout-form').submit();">Kijelentezés</a>
              <form id="logout-form" action="/logout" method="POST" >
                @csrf
              </form>
            </li>    
            <li class="nav-item ms-lg-auto">
              <a class="btn btn-outline-secondary btn-sm" href="{{ route('profile') }}">Saját fiók</a> 
            </li>
        </div>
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

