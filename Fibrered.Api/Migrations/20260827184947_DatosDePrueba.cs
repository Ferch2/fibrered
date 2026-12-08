


using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Fibrered.Api.Migrations
{
    // Etapa 2 — Datos de prueba: cuatro rubros y nueve productos. Los seis insumos son los que la
    // version 2 tenia inventados en src/datos/productos.js; los tres tipos de telefonia se sumaron despues,
    // Va por migracion y no por un endpoint de siembra
    // porque asi la base queda igual en todas las maquinas con un solo comando.
    // Es la unica migracion escrita a mano: se genera vacia y solo inserta datos, no toca el esquema.
    public partial class DatosDePrueba : Migration
    {
        // Fecha fija: una migracion tiene que producir siempre el mismo resultado en cada maquina.
        private static readonly DateTimeOffset Semilla = new DateTimeOffset(2026, 8, 25, 0, 0, 0, TimeSpan.Zero);

        private static readonly string[] ColumnasCategoria = {
            "id", "nombre", "orden", "activo", "creado_en", "actualizado_en"
        };

        private static readonly string[] ColumnasProducto = {
            "id", "categoria_id", "nombre", "descripcion", "precio", "imagen_url",
            "disponible", "activo", "creado_en", "actualizado_en"
        };

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "categorias",
                columns: ColumnasCategoria,
                values: new object[,] {
                    {1L, "Internet", 1, true, Semilla, Semilla},
                    {2L, "TV",  2, true, Semilla, Semilla},
                    {3L, "Servicio-Iot", 3, true, Semilla, Semilla},
                    {4L, "Telefonia", 4, true, Semilla, Semilla}
                });       

            // imagen_url guarda una ruta relativa y nunca el host: guardar el host invalidaria todas
            // las imagenes al mover la API de maquina. Los archivos viven en wwwroot/seed/productos.
            migrationBuilder.InsertData(
                table: "productos",
                columns: ColumnasProducto,
                values: new object[,] {
                    {1L, 1L, "Internet 300 Mb", "Alta Velociad, Especial uso familiar-estudiante.", 35000m, "seed/productos/Internet 300 Mb.jpg", true, true, Semilla, Semilla},
                    {2L, 1L, "Internet 500 Mb", "Super Velocidad, Recomendada uso gamer-plataformas.", 45000m, "seed/productos/Internet 500 Mb.jpg", true, true, Semilla, Semilla},
                    {3L, 1L, "Internet 1000 Mb", "Extrema Velocidad, Especial Full gamers.", 55000m, "seed/productos/Internet 1000 Mb.jpg", true, true, Semilla, Semilla},
                    {4L, 2L, "TV Analogica y Digital", "80 canales HD.", 18000m, "seed/productos/TV Digital.jpg", true, true, Semilla, Semilla},
                    // El unico no disponible: sirve para ver en pantalla que "dado de baja" y "hoy
                    // no hay para entregar" son dos cosas distintas.
                    {5L, 2L, "IPTV", "Mas de 200 canales incluso plataformas, aun en desarrollo.", 15000m, "seed/productos/IPTV.jpg", false, true, Semilla, Semilla},
                    {6L, 3L, "Servicio-Iot", "Protocolos especiales, control a distancia ditintos sensores.", 15000m, "seed/productos/Servicio-Iot.jpg", true, true, Semilla, Semilla},
                    {7L, 4L, "Telefonia basica", "Llamadas locales sin costo, 500 minutos interurbanos.", 15000m, "seed/productos/Telefonia basica.jpg", true, true, Semilla, Semilla},
                    {8L, 4L, "Telefonia IP", "Disponibilidad de servicio Centrex, Multiples internos.", 25000m, "seed/productos/Telefonia IP.jpg", true, true, Semilla, Semilla},
                    {9L, 4L, "Telefonia IP-sobre dispositivo movil", "Funcionamiento en todo el mundo.", 35000m, "seed/productos/Telefonia IP-sobre dispositivo movil.jpg", true, true, Semilla, Semilla}
                });      
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Primero los productos: la clave foranea no deja borrar una categoria con productos.
            for(long id = 1; id <= 9; id++) migrationBuilder.DeleteData(table: "productos", keyColumn: "id", keyValue: id);
            for(long id = 1; id <= 4; id++) migrationBuilder.DeleteData(table: "categorias", keyColumn: "id", keyValue: id);
        }
    }
}