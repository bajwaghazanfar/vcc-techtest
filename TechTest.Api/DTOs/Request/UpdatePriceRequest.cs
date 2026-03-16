using System.ComponentModel.DataAnnotations;

namespace TechTest.Api.DTOs.Request;

public record UpdatePriceRequest(
    decimal NewPrice
);