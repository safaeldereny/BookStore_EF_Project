using System;
using System.ComponentModel.DataAnnotations;

namespace BookStoreEFProject1.Models
{
    // Q1: Why did the property "Id" become a Primary Key without any explicit configuration?
    // Answer: EF Core recognizes a property named "Id" or "<ClassName>Id" as a primary key by convention.

    // Q2: Why is "PublishedDate" nullable while "Price" is not?
    // Answer: Because Price is a non-nullable type (decimal), EF Core maps it as NOT NULL.
    //         PublishedDate is a nullable DateTime (DateTime?), so EF Core maps it as NULLABLE.

    public class Book
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Title { get; set; }

        [Required]
        public decimal Price { get; set; }

        public DateTime? PublishedDate { get; set; }
    }
}