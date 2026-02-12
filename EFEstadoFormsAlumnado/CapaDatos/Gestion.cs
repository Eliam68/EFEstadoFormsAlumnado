using System;
using System.Collections.Generic;
using System.Linq;
using BuscarServidor;
using Entidades;

namespace CapaDatos
{

    public static class Gestion

    {
        static string baseDatos = "Estado"; // Nombre de la base de datos 
        static string servidor = MiServidor.Servidor(out string errores);
        static string modelo = "res://*/Model.csdl|res://*/Model.ssdl|res://*/Model.msl";

        static string cadenaConexion = $@"metadata={modelo};provider=System.Data.SqlClient;provider connection string=""data source={servidor};initial catalog={baseDatos};integrated security=True;encrypt=True;trustservercertificate=True;MultipleActiveResultSets=True;App=EntityFramework""";
       
        private static EstadoEntities contexto = new EstadoEntities(cadenaConexion);

        public static List<Provincia> ObtenerProvincias()
        {
            return contexto.Provincias.OrderBy(p => p.Nombre).ToList();
        }

        public static List<Localidade> ObtenerLocalidades()
        {
            return contexto.Localidades.OrderBy(h => h.NumHab >= 0).OrderBy(l => l.Nombre).ToList();
        }


        public static List<Localidade> ObtenerLocalidadesAbandonadasPorIdProvincia(string idProvincia)
        {
            if (string.IsNullOrEmpty(idProvincia) || idProvincia == "")
                return contexto.Localidades
                    .Where(l => l.NumHab == 0 || l.NumHab == null)
                    .OrderBy(l => l.Nombre)
                    .ToList();
            else
            {
                return contexto.Localidades
                 .Where(l => l.Provincia.Id == idProvincia).Where(l => l.NumHab == 0 || l.NumHab == null)
                 .OrderBy(l => l.Nombre)
                 .ToList();
            }
        }

        public static Provincia ObtenerProvinciaPorId(string idProvincia)
        {
            return contexto.Provincias.FirstOrDefault(p => p.Id == idProvincia);
        }

        public static List<Localidade> ObtenerLocalidadesMasPequeñas()
        {
            int minHabitantes = contexto.Localidades.Where(l => l.NumHab > 0).Min(l => l.NumHab).Value;
            return contexto.Localidades
                .Where(l => l.NumHab == minHabitantes)
                .OrderBy(l => l.Provincia.Nombre)
                .ThenBy(l => l.Nombre)
                .ToList();
        }

        public static List<Localidade> ObtenerLocalidadesPorProvinciaYPrefijo(string idProvincia, string prefijo)
        {
            Provincia provincia = ObtenerProvinciaPorId(idProvincia);
            if (provincia == null)
                return null;

            return provincia.Localidades
                .Where(l => l.Nombre.ToUpper().StartsWith(prefijo.ToUpper()))
                .OrderBy(l => l.Nombre)
                .ToList();


        }

        public static string BorrarLocalidadesPorProvinciaYPrefijo(string idProvincia, string prefijo)
        {
            try
            {
                Provincia provincia = ObtenerProvinciaPorId(idProvincia);
                if (provincia == null)
                    return $"No existe ninguna provincia con el identificador {idProvincia}";

                var localidadesABorrar = provincia.Localidades
                    .Where(l => l.Nombre.ToUpper().StartsWith(prefijo.ToUpper()))
                    .ToList();

                if (localidadesABorrar.Count == 0)
                    return $"{provincia.Nombre} no tiene localidades que comiencen por {prefijo}";

                List<string> nombresBorrados = localidadesABorrar.Select(l => l.Nombre).ToList();
                int cantidad = localidadesABorrar.Count;

                foreach (var localidad in localidadesABorrar)
                {
                    contexto.Localidades.Remove(localidad);
                }
                contexto.SaveChanges();

                return $"En {provincia.Nombre} se han borrado {cantidad} localidades que comenzaban por {prefijo}: {string.Join(", ", nombresBorrados)}";
            }
            catch (Exception ex)
            {
                return $"No se ha podido borrar por {ex.Message}";
            }
        }

        public static string AltaLocalidad(int id, string nombre, string idProv, int? numHab)
        {
            try
            {
                Provincia provincia = ObtenerProvinciaPorId(idProv.ToUpper());
                if (provincia == null)
                    return $"No existe ninguna provincia con el identificador {idProv}";

                if (contexto.Localidades.Any(l => l.Id == id))
                    return $"Ya existe una localidad con el identificador {id}";

                Localidade nuevaLocalidad = new Localidade
                {
                    Id = id,
                    Nombre = nombre,
                    IdProv = idProv.ToUpper(),
                    NumHab = numHab
                };

                contexto.Localidades.Add(nuevaLocalidad);
                contexto.SaveChanges();

                return $"Se ha añadido la localidad {nombre} a {provincia.Nombre}";
            }
            catch (Exception ex)
            {
                
                return $"No se ha podido añadir la localidad: {ex.Message}";
            }
        }
    }
}
