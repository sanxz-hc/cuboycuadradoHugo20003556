using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cuboycuadradoHugo20003556
{
	[System.ComponentModel.DataAnnotations.Schema.Table("resultado")]
	public class Resultado
	{
		[PrimaryKey]
		[AutoIncrement]
		[System.ComponentModel.DataAnnotations.Schema.Column("id")]
		public int Id { get; set; }
		[System.ComponentModel.DataAnnotations.Schema.Column("numero")]
		public string? Numero { get; set; }
		[System.ComponentModel.DataAnnotations.Schema.Column("cubo")]
		public string? Cubo { get; set; }
		[System.ComponentModel.DataAnnotations.Schema.Column("cuadrado")]
		public string? Cuadrado { get; set; }
	}
}
