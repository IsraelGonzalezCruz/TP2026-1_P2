using SistemaGimnasio.Modelos;
using SistemaGimnasio.Servicios;

namespace SistemaGimnasio.Test
{
    public class AsiganaorRutinasTests
    {
        [Fact]

        public void AsignarRutinaAUsuario_DebeAsignarCorrectamente()
        {
            // Arrange
            Usuario usuario = new Usuario("Maria", 22, "Cardio");
            Rutina rutina = new Rutina("Rutina Cardio", 90);

            AsignadorRutinas asignador = new AsignadorRutinas();
            // Act
            asignador.AsignarRutinaAUsuario(usuario, rutina);

            // Assert
            Assert.Equal(rutina, usuario.RutinaAsiganada);
        }
        [Fact]

        public void AsignarUsuarioAEntrenador_DebeIncluirUsuario()
        {
            // Arrange
            Usuario usuario = new Usuario("Carlos", 30, "Resistencia");
            Entrenador entrenador = new Entrenador("Pedro", "Resistencia");
           
            AsignadorRutinas asignador = new AsignadorRutinas();
            // Act
            asignador.AsignarUsuarioAEntrenador(usuario, entrenador);
            // Assert
            Assert.Contains(usuario, entrenador.ObtenerUsuariosAsignados());
        }

    }
}
