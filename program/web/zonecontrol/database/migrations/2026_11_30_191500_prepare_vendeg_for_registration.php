<?php

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    public function up(): void
    {
        if (!Schema::hasTable('vendeg')) {
            return;
        }

        Schema::table('vendeg', function (Blueprint $table) {
            $table->unsignedInteger('jogId')->nullable()->change();
            $table->unsignedInteger('kartyaId')->nullable()->change();
            $table->unsignedInteger('foglalasId')->nullable()->change();
            $table->string('remember_token', 100)->nullable();
            $table->unique('vEmail', 'vendeg_vemail_unique');
        });
    }

    public function down(): void
    {
        if (!Schema::hasTable('vendeg')) {
            return;
        }

        Schema::table('vendeg', function (Blueprint $table) {
            $table->dropUnique('vendeg_vemail_unique');
            $table->dropColumn('remember_token');
            $table->unsignedInteger('jogId')->nullable(false)->change();
            $table->unsignedInteger('kartyaId')->nullable(false)->change();
            $table->unsignedInteger('foglalasId')->nullable(false)->change();
        });
    }
};
