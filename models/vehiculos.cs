using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace rentcart.models;

[Table("VEHICULO")]
public class Vehiculo{
    [Key]
    [Column("ID_VEHICULO")]
    public int Id{ get; set; }
    [Column("TIPO")]
    public required string Tipo {  get; set; }
    [Column("MARCA_NOMBRE")]
    public required string MarcaNombre {  get; set; }
    [Column("PLACA")]
    public required string Placa {  get; set; }
    [Column("LANZAMIENTO")]
    public required int Lanzamiento { get; set; }


}



