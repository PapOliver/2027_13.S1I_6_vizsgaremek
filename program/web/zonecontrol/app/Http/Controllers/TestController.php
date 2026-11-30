<?php

    namespace App\Http\Controllers;
    use Illuminate\Http\Request;
    use Exception;
    use Illuminate\Database\QueryException;

    class TestController
    {
       public function main()
    {
        return view('pages.main');
    }
            
       
    }


