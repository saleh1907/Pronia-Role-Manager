using Microsoft.EntityFrameworkCore;
using ProniaTwo.Models.Common;
using System.ComponentModel.DataAnnotations;

namespace ProniaTwo.Models;

public class Productt:BaseEntity
{
 
    public string Name { get; set; }
 
    public string Description { get; set; }

    public decimal Price { get; set; }

    public Category?  Category { get; set; }
   
    public int CategoryId { get; set; }
    public string CategorySlug {  get; set; }
    public string MainImagePath { get; set; }
     public string HoverImagePath { get; set; }
    public ICollection<ProductImage> ProductImages { get; set; } = [];

    public ICollection<ProductTag> ProductTags { get; set; } = [];

}

