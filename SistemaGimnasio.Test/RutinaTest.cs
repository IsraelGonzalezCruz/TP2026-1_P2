using SistemaGimnasio.Modelos;

namespace SistemaGimnasio.Test
{
    public class RutinaTest
    {
        [Fact]
        public void RegistrarEjercicio_DeberiaAgregarALista()
        {
            // Arrange
            Rutina rutina =new Rutina("Básica", 45);
            Ejercicio ejercicio = new Ejercicio("Flexiones", 3, 15,60);
            Ejercicio ejercicio2 = new Ejercicio("Lagartijas", 10, 5, 30);


            // Act
            rutina.AgregarEjercicio(ejercicio);
            rutina.AgregarEjercicio(ejercicio2);

            // Assert
            Assert.NotEmpty(rutina.ObtenerEjercicios());

        }
    }
}