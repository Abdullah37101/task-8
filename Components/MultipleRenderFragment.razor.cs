namespace Task8.Components;

public partial class MultipleRenderFragment
{
    [Parameter] public RenderFragment? FirstRenderFragment { get; set; }
    [Parameter] public RenderFragment? SecondRenderFragment { get; set; }
}