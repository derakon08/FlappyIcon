using Godot;
using Godot.Collections;


[Tool]
public static partial class saveState
{
	private static int[] score = new int[5] { 0, 0, 0, 0, 0 };
	private static (string[], int[][]) leaderboard = new();


	private static FileSaverResource file = new();
	private const string filepath ="user://SaveIcon.tres";
	private static string CurrentTag;
	private static int TagIndex = -1;

	public static (string[], int[][]) GetSaveState(){return leaderboard;}
	public static int GetTagIndex(){return TagIndex;}
	public static void SetTag(string tag){
		CurrentTag = tag;
		leaderboard.Item1[TagIndex] = tag;
		SetFile();
	}
	

	static saveState()
	{
		FillArrays();
		LoadGame();
		pointTaken.Reset();
		CurrentTag = "AAA";
		System.Array.Clear(uiScore.lastTime);
	}

	public static void SaveGame()
	{
		UpdateScoreArray();
		TagIndex = UpdateScore();
		//create and save a resource
		SetFile();
		LoadGame();
	}	


	private static void LoadGame()
	{ 
		if (ResourceLoader.Exists(filepath)){
			file = (FileSaverResource)ResourceLoader.Load(filepath); 

			if (file.savedScores.Count > 0){
				file.savedTags.CopyTo(leaderboard.Item1, 0);
				file.savedScores.CopyTo(leaderboard.Item2, 0);

			} else GD.Print("Empty savedScores //saveState");
		} else GD.Print("No file //saveState");
	}

	private static int UpdateScore()
	{
		int index = -1;
		for (int i = 0; i < leaderboard.Item2.Length; i++)
		{
			
			var intList = leaderboard.Item2[i];
			
			if (score[4] > intList[4] ||
				(score[4] == intList[4] && score[0] > intList[0]) ||
				(score[4] == intList[4] && score[0] == intList[0] && score[1] > intList[1]) ||
				(score[4] == intList[4] && score[0] == intList[0] && score[1] == intList[1] && score[2] > intList[2]) ||
				(score[4] == intList[4] && score[0] == intList[0] && score[1] == intList[1] && score[2] == intList[2] && score[3] > intList[3])) {
				
				index = i;
				AddScore(CurrentTag, score, i);
				break;
			}
		}
		return index;
	}

	private static void AddScore(string tag, int[] score, int index)
	{
		if (index < 0 || index >= leaderboard.Item1.Length){
			GD.Print("Failed AddScore");
			return;
		}else{
			for (int i = leaderboard.Item1.Length - 1; i > index; i--)
			{
				//make space
				leaderboard.Item1[i] = leaderboard.Item1[i - 1];
				leaderboard.Item2[i] = leaderboard.Item2[i - 1];
			}

			leaderboard.Item1[index] = tag;
			leaderboard.Item2[index] = new int[score.Length]; //erase the reference
			score.CopyTo(leaderboard.Item2[index], 0);
		}
	}

	private static void SetFile(){
		Array<string> stringArray = new();
		Array<int[]> intJaggedArray = new();
		for (int i = 0; i < leaderboard.Item1.Length; i++){
			stringArray.Add(leaderboard.Item1[i]);
			intJaggedArray.Add(leaderboard.Item2[i]);
		}

		file.savedTags = stringArray.Duplicate(true);
		file.savedScores = intJaggedArray.Duplicate(true);

		var assureSave = ResourceSaver.Save(file, filepath);
		GD.Print(assureSave + "//saveState");
	}

	private static void UpdateScoreArray(){
		for (int i = 0; i < 4; i++)
		 { score[i] = uiScore.lastTime[i]; }
		score[4] = pointTaken.GetThePoints();
	}

	private static void FillArrays()
	{
		if (leaderboard.Item1 == null || leaderboard.Item2 == null)
		{
			if (leaderboard.Item1 == null)
			{
				leaderboard.Item1 = new string[10];
				System.Array.Fill(leaderboard.Item1, "AAA");
			}

			if (leaderboard.Item2 == null)
			{
				leaderboard.Item2 = new int[10][];
				for (int i = 0; i < leaderboard.Item2.Length; i++)
				{
					leaderboard.Item2[i] = new int[] { 0, 0, 0, 0, 0 };
				}
			}
		}	
	}

	public static void TestPrint(string text, bool test = false){
		GD.Print($"Test called: {text}");

		if (test){
				GD.Print("Item1:");
			foreach (var item in leaderboard.Item1){
				GD.Print(item);
			}
			GD.Print("Item2:");
			foreach(var array in leaderboard.Item2){
				foreach(var item in array){
					GD.Print(item);
				}
				GD.Print();
			}
		}
	}

}
