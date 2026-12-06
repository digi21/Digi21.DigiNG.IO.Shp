using Digi21.DigiNG.Entities;
using System;
using System.Collections;
using System.Collections.Generic;
using Digi21.Math;
using Digi21.Tasks;

namespace Digi21.DigiNG.IO.Shp
{
    public class Shp : IDrawingFile, IDisposable
    {
        public event ProgressEventHandler ProgressChanged;
        public event ResultsAddedEventHandler ResultsAdded;
        public event TaskAddedEventHandler TaskAdded;

        public Shp(string path) => throw null;
        public Shp(string path, DigiTab.DigiTab digiTab) => throw null;
        public Shp(string path, CodePage codePage) => throw null;
        public Shp(string path, DelegateGetWkt GetWkt) => throw null;
        public Shp(string path, bool readOnly) => throw null;
        public Shp(string path, DigiTab.DigiTab digiTab, CodePage codePage) => throw null;
        public Shp(string path, DigiTab.DigiTab digiTab, DelegateGetWkt GetWkt) => throw null;
        public Shp(string path, DigiTab.DigiTab digiTab, bool readOnly) => throw null;
        public Shp(string path, DelegateGetWkt GetWkt, CodePage codePage) => throw null;
        public Shp(string path, DelegateGetWkt GetWkt, bool readOnly) => throw null;
        public Shp(string path, bool readOnly, CodePage codePage) => throw null;
        public Shp(string path, DigiTab.DigiTab digiTab, DelegateGetWkt GetWkt, CodePage codePage) => throw null;
        public Shp(string path, DigiTab.DigiTab digiTab, DelegateGetWkt GetWkt, bool readOnly) => throw null;
        public Shp(string path, DigiTab.DigiTab digiTab, bool readOnly, CodePage codePage) => throw null;
        public Shp(string path, DelegateGetWkt GetWkt, bool readOnly, CodePage codePage) => throw null;
        public Shp(string path, DigiTab.DigiTab digiTab, DelegateGetWkt GetWkt, bool readOnly, CodePage codePage) => throw null;
        public ReadOnlyComplex Add(Complex complex) => throw null;
        public void Add(Entity entity) => throw null;
        public ReadOnlyLine Add(Line line) => throw null;
        public ReadOnlyPoint Add(Point point) => throw null;
        public ReadOnlyPolygon Add(Polygon polygon) => throw null;
        public ReadOnlyText Add(Text text) => throw null;
        public void Add(IEnumerable<Entity> entities) => throw null;
        public void Delete(Entity entity) => throw null;
        public void Delete(IEnumerable<Entity> entities) => throw null;
        public void Dispose() => throw null;
        protected virtual void Dispose(bool A_0) => throw null;
        ~Shp() => throw null;
        public IEnumerator<Entity> GetEnumerator() => throw null;
        IEnumerator IEnumerable.GetEnumerator() => throw null;
        public string Wkt => throw null;
        public bool Visible { get => throw null; set => throw null; }

        /// <summary>
        /// Obtiene o establece el número de decimales al que se redondean las coordenadas de cada entidad antes de
        /// guardarla en el archivo. Si Precision vale 0, las coordenadas no se redondean. El valor predeterminado de
        /// Precision es 0.
        /// </summary>
        /// <remarks>
        /// La propiedad Precision se puede cambiar en cualquier momento después de crear el objeto Shp. El valor vigente
        /// al llamar a <see cref="Add(Entity)">Add</see> es el que se aplica a esa entidad.
        /// Precision no modifica el número de decimales de los campos de la tabla <c>.dbf</c>. El esquema de la tabla
        /// definido en el DigiTab determina ese número.
        /// </remarks>
        /// <exception cref="ArgumentOutOfRangeException">Si el valor no está entre 0 y 12, ambos incluidos.</exception>
        public int Precision { get => throw null; set => throw null; }

        public IDictionary<string, int> DatabaseTables => throw null;
        public bool CanWrite { get; }
        public bool CanRead { get; }
        public string Path => throw null;
        public string ConnectionString => throw null;
        public int IndexOf(Entity entity) => throw null;

        #region IWindow3D
        public Point3D W => throw null;
        public Point3D SW => throw null;
        public Point3D S => throw null;
        public Point3D SE => throw null;
        public Point3D E => throw null;
        public Point3D NE => throw null;
        public Point3D N => throw null;
        public Point3D NW => throw null;
        public Point3D Center => throw null;
        public double Depth => throw null;
        public double Height => throw null;
        public double Width => throw null;
        public bool Valid => throw null;
        public double Zmax { get => throw null; set => throw null; }
        public double Ymax { get => throw null; set => throw null; }
        public double Xmax { get => throw null; set => throw null; }
        public double Zmin { get => throw null; set => throw null; }
        public double Ymin { get => throw null; set => throw null; }
        public double? Xmin { get => throw null; set => throw null; }
        #endregion
    }
}

