using AppForSEII.Web.API;

namespace AppForSEII.Web
{
    public class MaterialAlquiladoStateContainer
    {
        // Alquiler que estamos preparando
        public MaterialAlquiladoForCreateDTO Alquiler { get; private set; }
            = new MaterialAlquiladoForCreateDTO()
            {
                Materiales = new List<MaterialAlquiladoItemForCreateDTO>()
            };

        // Guardamos los datos originales de los materiales seleccionados (nombre, precio, stock)
        private readonly Dictionary<int, MaterialDTO> materialesSeleccionados = new();

        public IReadOnlyDictionary<int, MaterialDTO> MaterialesSeleccionados => materialesSeleccionados;

        // Precio total del carrito calculado a partir de cantidad * precio unitario
        public double PrecioTotal
        {
            get
            {
                return Alquiler.Materiales.Sum(item =>
                    materialesSeleccionados.TryGetValue(item.MaterialId, out var material)
                        ? material.Precio * item.Cantidad
                        : 0);
            }
        }

        // Notifica los cambios del carrito
        public event Action? OnChange;

        private void NotifyStateChanged()
        {
            OnChange?.Invoke();
        }

        // Anadir un material al carrito
        public void AgregarMaterial(MaterialDTO material)
        {
            // No permitir materiales sin stock disponible
            if (material.Cantidad <= 0)
            {
                return;
            }

            // Evitar anadir dos veces el mismo material
            if (Alquiler.Materiales.Any(m => m.MaterialId == material.IdMaterial))
            {
                return;
            }

            Alquiler.Materiales.Add(
                new MaterialAlquiladoItemForCreateDTO()
                {
                    MaterialId = material.IdMaterial,
                    Cantidad = 1
                });

            materialesSeleccionados[material.IdMaterial] = material;

            NotifyStateChanged();
        }

        // Eliminar un material del carrito
        public void EliminarMaterial(int materialId)
        {
            var item = Alquiler.Materiales.FirstOrDefault(
                m => m.MaterialId == materialId);

            if (item != null)
            {
                Alquiler.Materiales.Remove(item);
                materialesSeleccionados.Remove(materialId);

                NotifyStateChanged();
            }
        }

        // Actualizar la cantidad de unidades a alquilar de un material
        public void ActualizarCantidad(MaterialDTO material, int cantidad)
        {
            var item = Alquiler.Materiales.FirstOrDefault(
                m => m.MaterialId == material.IdMaterial);

            if (item == null ||
                cantidad < 1 ||
                cantidad > material.Cantidad)
            {
                return;
            }

            item.Cantidad = cantidad;

            NotifyStateChanged();
        }

        // Vaciar el carrito
        public void VaciarCarrito()
        {
            if (Alquiler.Materiales.Any())
            {
                Alquiler.Materiales.Clear();
                materialesSeleccionados.Clear();

                NotifyStateChanged();
            }
        }

        // Limpiar el alquiler después de procesarlo en el Create
        public void AlquilerProcesado()
        {
            Alquiler = new MaterialAlquiladoForCreateDTO()
            {
                Materiales = new List<MaterialAlquiladoItemForCreateDTO>()
            };

            materialesSeleccionados.Clear();

            NotifyStateChanged();
        }
    }
}