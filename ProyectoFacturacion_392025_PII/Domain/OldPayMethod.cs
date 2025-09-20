namespace ProyectoFacturacion_392025_PII.Domain
{
    public class OldPayMethod
    {
        // 1.68B Creamos la clase para el metodo de pago y sus atributos
        public int Id { get; set; }
        public string Name { get; set; }

        public override string ToString()
        {
            return "Nombre: " + Name ;
        }
    }
}