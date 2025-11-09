using acalderonS5Online.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace acalderonS5Online.Utils
{
    public class PersonRepo
    {
        string _dbPath;
        private SQLiteConnection conn;
        public string mensaje { get; set; }

        public void init()
        {
            if (conn is not null)
                return;
            conn = new(_dbPath);
            conn.CreateTable<Models.Persona>();
        }

        public PersonRepo(string dbPath)
        {
            _dbPath = dbPath;
        }
        //CRUD
        public void AddNewPerson(string _nombre)
        {
            int result = 0;
            try
            {
                //Insertar la persona
                init();
                if(string.IsNullOrEmpty(_nombre))
                    throw new Exception("El nombre no puede estar vacío");
                Persona person = new() { Nombre = _nombre };
                result = conn!.Insert(person);
                mensaje= string.Format("Dato Ingresado de forma exitosa"+" ", result +" "+ _nombre);
            }
            catch (Exception ex)
            {
                mensaje=string.Format("Error Agregar: "+ex.Message);
            }
        }
        //MOSTRAR / LISTAR
        public List<Persona> GetAllPeople() 
        {
            try
            {
                init();
                return conn.Table<Persona>().ToList();
                mensaje = string.Format("Consulta exitosa");
            }
            catch (Exception ex)
            {

                mensaje = string.Format("Error Listar: " + ex.Message);
            }
            return new List<Persona>();
        }

        //Eliminar persona
        public void BorrarPersona(int _id)
        {
            try
            {
                init();
                var id = conn.Table<Persona>().FirstOrDefault(p => p.Id == _id);
                if (id != null)
                {
                    conn.Delete(id);
                    mensaje = string.Format("Registro eliminado exitosamente");
                }
                else
                {
                    mensaje = string.Format("Id no existe");
                }
            }
            catch (Exception ex)
            {
                mensaje = string.Format("Error Delete: " + ex.Message);
            }
        }

        //Actualizar persona
        public void UpdatePersona(int _id, string _nuevoNombre)
        {
            try
            {
                init();
                var id = conn.Table<Persona>().FirstOrDefault(p => p.Id == _id);
                if (id != null)
                {
                    id.Nombre = _nuevoNombre;
                    conn.Update(id);
                    mensaje = string.Format("Registro actualizado exitosamente");
                }
                else
                {
                    mensaje = string.Format("El id ingresado no existe");
                }
            }
            catch (Exception ex)
            {
                mensaje = string.Format("Error Update: " + ex.Message);
            }
        }
    }
}
