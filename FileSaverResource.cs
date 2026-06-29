using Godot;
using Godot.Collections;

[GlobalClass][Tool]
public partial class FileSaverResource : Resource
{
	[Export]
	public Array<string> savedTags = new();
	[Export]
	public Array<int[]> savedScores = new(); 
}
