using System.Collections.Generic;
using cliente;
using cadete;

namespace pedidos
{
    public enum estadoEntrega
    {
        pendiente,
        entregado,
        cancelado,
    }
    public class Pedidos
    {
        private int numero;
        private Cliente nuevo = new Cliente();
        private  estadoEntrega estado;
        private Cadete ?cadete = null;
        

        public Pedidos( string nombreCliente,string direccion,int telefono)
        {
            this.numero = telefono*2;//ASI ES UNICO EL ID
            this.nuevo.nombre = nombreCliente;
            this.nuevo.direccion = direccion;
            this.nuevo.telefono = telefono;
            this.estado = estadoEntrega.pendiente;
        }

        public void asignaCadete(int idCadete,string nombre,string direccion){
            this.cadete = new Cadete(idCadete,nombre,direccion);
             
        }
        public void quitarCadete(){
            this.cadete = null;
        }
        public int idCadete(){
            return cadete.Id;
        }
        public int Numero{
            get{return numero;}
        }
         public estadoEntrega Estado{
            get { return estado; }
        }
 
        public void verDireccionCliente(){
            Console.WriteLine(" direccion:"+nuevo.direccion);
        }
        public void verDatosCliente(){
            Console.WriteLine("Datos Cliente Nombre:"+nuevo.nombre+" telefono:"+nuevo.telefono+"numero pedido:"+numero);
        }
        public void cambiarEstadoPedido(int nuevoEstado){
            if (nuevoEstado == 1)
            {
                estado = estadoEntrega.entregado;
            }
            if (nuevoEstado == 2)
            {
                estado = estadoEntrega.cancelado;
            }
            if(nuevoEstado == 3){
                estado = estadoEntrega.pendiente;
            }
        }
        
    }
}