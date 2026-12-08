using App.Models;

namespace App.ViewModels;

public class HomeVm
{
    public Slider? Slider { get; set; }
    public List<WhyUs> WhyUs { get; set; } = [];
}
