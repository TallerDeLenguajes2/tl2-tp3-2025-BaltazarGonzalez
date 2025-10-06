using System.Linq;
using cadete;
using pedidos;
using System.Text.Json;

    public interface IAccesoADatos
    {
        List<Cadete>cargarDatos();
        
    }
   
    
    public class AccesoADatosCsv:IAccesoADatos{
        
        private string ruta;
        public AccesoADatosCsv (string rutaArch){
        ruta = rutaArch;
        }
        public List<Cadete>cargarDatos(){
            List<Cadete>cadetes = new List<Cadete>();
            string[]lineas = File.ReadAllLines(ruta);
            foreach (var linea in lineas.Skip(1))
            {
                var datos = linea.Split(",");
                int id = int.Parse(datos[0]);
                string nombre = datos[1];
                string direccion = datos[2];

                Cadete nuevo = new Cadete(id,nombre,direccion);
                cadetes.Add(nuevo);
            
            }
            return cadetes;
        }  
    
    }
    public class AccesoADatosJson:IAccesoADatos{
        
        private string ruta;
        public AccesoADatosJson(string rutaArchivo){
            ruta = rutaArchivo;
        }
        public List<Cadete>cargarDatos(){
            string json = File.ReadAllText(ruta);
            List<Cadete>cadetes = JsonSerializer.Deserialize<List<Cadete>>(json);
            return cadetes;

        }

    }
