using System.Collections.Generic;
using pedidos;
using cadete;
namespace cadeteria
{
    public class Cadeteria
    {
        public string nombre;
        private int telefono;
        private List<Cadete>cadetes=new List<Cadete>();
        private List<Pedidos>listadoPedidos = new List<Pedidos>();

        public void asignarCadeteApedidos(int idCadete,int idPedido){
            
            Pedidos ?pedidoEncontrado = null;
            Cadete ?cadeteEncontrado = null;
            foreach (Pedidos a in listadoPedidos)
            {
                if (a.Numero == idPedido)
                {
                    pedidoEncontrado = a;
                }
            }

            if(pedidoEncontrado != null){
                
                foreach (Cadete b in cadetes)
                {
                    if (b.Id == idCadete)
                    {
                        cadeteEncontrado = b;
                    }
                }
            }else
            {
                Console.WriteLine("no se encontro pedido\n");
            }

            if (pedidoEncontrado != null && cadeteEncontrado != null)
            {
                pedidoEncontrado.asignaCadete(cadeteEncontrado.Id,cadeteEncontrado.Nombre,cadeteEncontrado.Direccion);
                Console.WriteLine("cadete asignado al pedido\n");
            }else
            {
                Console.WriteLine("no se encontro pedido ni cadete\n");
            }
        }

        public void AgragarPedido(string nombreC,string direccion,int telefono){
            Pedidos nuevo = new Pedidos(nombreC,direccion,telefono);
            listadoPedidos.Add(nuevo);
        }

        public float JornalACobrar(int idCadete){
            float cobra = 0;
            foreach (Pedidos pedido in listadoPedidos)
            {
                if (pedido.idCadete() == idCadete)
                {
                    if (pedido.Estado == estadoEntrega.entregado)
                    {
                        cobra+= 500;
                    }
                }
            }
            return cobra;
        }

        public List<string> datosCadetes(){
            List<string>datos = new List<string>();
            foreach (Cadete a in cadetes)
            {
                datos.Add(a.VerDatosCadete());
            }
            return datos;
        }
        public Cadeteria(string nombre,int telefono){
           
            this.nombre = nombre;
            this.telefono = telefono;
        }

        public void AgregaCadetes(string nombre,string direccion,int id){
            Cadete nuevo = new Cadete(id,nombre,direccion);
            cadetes.Add(nuevo);
        }
        public string obtenerNombreCadeteria(){
            return nombre;
        }
        public int telefonoCadeteria(){
            return telefono;
        }
          public void reasingarPedido(int idPedido,int idCadete){
            Cadete anterior = null;
            Cadete elegido = null;
            Pedidos cambiado = null;
            foreach (Cadete a in cadetes)
            {
                foreach (Pedidos p in listadoPedidos)
                {
                    
                    
                    if (p.Numero == idPedido)
                    {
                        anterior = a;
                        cambiado = p;
                        
                    }
                }
                if (a.Id == idCadete)
                {
                    elegido = a;
                }
            }
            if (elegido !=null && cambiado != null)
            {

                cambiado.quitarCadete();
                asignarCadeteApedidos(idCadete,idPedido);
                
                Console.WriteLine("pedido reasignado");
            }else
            {
                Console.WriteLine("error pa");
            }
            
        }
        
    }
}