using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "TextureTile", menuName = "3D Tile/Texture Tile", order = 4)]
public class OverrideTile : TileType
{
	public TileChunkData quad;

	public Vector2Int textureSize = new Vector2Int(128, 128);

	public Vector2Int tilePixelSize = new Vector2Int(128, 128);

	public int padding = 1;

	public List<OverrideTextureRule> rules = new List<OverrideTextureRule>
	{
		new OverrideTextureRule
		{
			label = "Full",
			adjacencies = new Adjacencies
			{
				nw = RuleType.Yes,
				n = RuleType.Yes,
				ne = RuleType.Yes,
				w = RuleType.Yes,
				e = RuleType.Yes,
				sw = RuleType.Yes,
				s = RuleType.Yes,
				se = RuleType.Yes
			},
			rotate = false,
			tilePos = new Vector2Int(0, 2)
		},
		new OverrideTextureRule
		{
			label = "Edge",
			adjacencies = new Adjacencies
			{
				nw = RuleType.Yes,
				n = RuleType.Yes,
				ne = RuleType.Yes,
				w = RuleType.Yes,
				e = RuleType.Yes,
				s = RuleType.No
			},
			rotate = true,
			tilePos = new Vector2Int(1, 3)
		},
		new OverrideTextureRule
		{
			label = "Corner",
			adjacencies = new Adjacencies
			{
				n = RuleType.Yes,
				ne = RuleType.Yes,
				w = RuleType.No,
				e = RuleType.Yes,
				s = RuleType.No
			},
			rotate = true,
			tilePos = new Vector2Int(0, 3)
		},
		new OverrideTextureRule
		{
			label = "Peninsula",
			adjacencies = new Adjacencies
			{
				n = RuleType.No,
				w = RuleType.No,
				e = RuleType.Yes,
				s = RuleType.No
			},
			rotate = true,
			tilePos = new Vector2Int(1, 0)
		},
		new OverrideTextureRule
		{
			label = "Island",
			adjacencies = new Adjacencies
			{
				n = RuleType.No,
				w = RuleType.No,
				e = RuleType.No,
				s = RuleType.No
			},
			rotate = false,
			tilePos = new Vector2Int(1, 2)
		},
		new OverrideTextureRule
		{
			label = "Isthmus",
			adjacencies = new Adjacencies
			{
				n = RuleType.No,
				w = RuleType.Yes,
				e = RuleType.Yes,
				s = RuleType.No
			},
			rotate = true,
			tilePos = new Vector2Int(3, 0)
		},
		new OverrideTextureRule
		{
			label = "Invert Corner",
			adjacencies = new Adjacencies
			{
				nw = RuleType.Yes,
				n = RuleType.Yes,
				ne = RuleType.Yes,
				w = RuleType.Yes,
				e = RuleType.Yes,
				sw = RuleType.No,
				s = RuleType.Yes,
				se = RuleType.Yes
			},
			rotate = true,
			tilePos = new Vector2Int(3, 3)
		},
		new OverrideTextureRule
		{
			label = "Opposite Invert Corners",
			adjacencies = new Adjacencies
			{
				nw = RuleType.Yes,
				n = RuleType.Yes,
				ne = RuleType.No,
				w = RuleType.Yes,
				e = RuleType.Yes,
				sw = RuleType.No,
				s = RuleType.Yes,
				se = RuleType.Yes
			},
			rotate = true,
			tilePos = new Vector2Int(3, 2)
		},
		new OverrideTextureRule
		{
			label = "Adjacent Invert Corners",
			adjacencies = new Adjacencies
			{
				nw = RuleType.No,
				n = RuleType.Yes,
				ne = RuleType.Yes,
				w = RuleType.Yes,
				e = RuleType.Yes,
				sw = RuleType.No,
				s = RuleType.Yes,
				se = RuleType.Yes
			},
			rotate = true,
			tilePos = new Vector2Int(3, 1)
		},
		new OverrideTextureRule
		{
			label = "Three Invert Corners",
			adjacencies = new Adjacencies
			{
				nw = RuleType.No,
				n = RuleType.Yes,
				ne = RuleType.Yes,
				w = RuleType.Yes,
				e = RuleType.Yes,
				sw = RuleType.No,
				s = RuleType.Yes,
				se = RuleType.No
			},
			rotate = true,
			tilePos = new Vector2Int(2, 2)
		},
		new OverrideTextureRule
		{
			label = "Corner With Invert Corner",
			adjacencies = new Adjacencies
			{
				n = RuleType.Yes,
				ne = RuleType.No,
				w = RuleType.No,
				e = RuleType.Yes,
				s = RuleType.No
			},
			rotate = true,
			tilePos = new Vector2Int(0, 1)
		},
		new OverrideTextureRule
		{
			label = "Edge With Left Invert Corner",
			adjacencies = new Adjacencies
			{
				nw = RuleType.No,
				n = RuleType.Yes,
				ne = RuleType.Yes,
				w = RuleType.Yes,
				e = RuleType.Yes,
				s = RuleType.No
			},
			rotate = true,
			tilePos = new Vector2Int(2, 0)
		},
		new OverrideTextureRule
		{
			label = "Edge With Right Invert Corner",
			adjacencies = new Adjacencies
			{
				nw = RuleType.Yes,
				n = RuleType.Yes,
				ne = RuleType.No,
				w = RuleType.Yes,
				e = RuleType.Yes,
				s = RuleType.No
			},
			rotate = true,
			tilePos = new Vector2Int(2, 3)
		},
		new OverrideTextureRule
		{
			label = "Edge With Two Invert Corners",
			adjacencies = new Adjacencies
			{
				nw = RuleType.No,
				n = RuleType.Yes,
				ne = RuleType.No,
				w = RuleType.Yes,
				e = RuleType.Yes,
				s = RuleType.No
			},
			rotate = true,
			tilePos = new Vector2Int(1, 1)
		},
		new OverrideTextureRule
		{
			label = "Four Invert Corners",
			adjacencies = new Adjacencies
			{
				nw = RuleType.No,
				n = RuleType.Yes,
				ne = RuleType.No,
				w = RuleType.Yes,
				e = RuleType.Yes,
				sw = RuleType.No,
				s = RuleType.Yes,
				se = RuleType.No
			},
			rotate = false,
			tilePos = new Vector2Int(2, 1)
		}
	};

	public TempChunkObject GetObject(Adjacencies adj)
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		int rotation = 0;
		OverrideTextureRule overrideTextureRule = null;
		foreach (OverrideTextureRule rule in rules)
		{
			bool flag = false;
			if ((!rule.rotate) ? CheckAdjacency(adj, rule.adjacencies) : CheckAdjacencyWithRotation(adj, rule.adjacencies, out rotation))
			{
				overrideTextureRule = rule;
				break;
			}
		}
		if (overrideTextureRule != null)
		{
			Vector2Int val = ((!overrideTextureRule.randomize) ? overrideTextureRule.tilePos : overrideTextureRule.randomTilesPos[Random.Range(0, overrideTextureRule.randomTilesPos.Count)]);
			Mesh val2 = Object.Instantiate<Mesh>(quad.meshFilter.sharedMesh);
			Vector2Int val3 = new Vector2Int(val.x * tilePixelSize.x + (val.x + 1) * padding, val.y * tilePixelSize.y + (val.y + 1) * padding);
			Vector2Int val4 = new Vector2Int((val.x + 1) * tilePixelSize.x + (val.x + 1) * padding, (val.y + 1) * tilePixelSize.y + (val.y + 1) * padding);
			Vector2 val5 = new Vector2((float)val3.x / (float)textureSize.x, (float)val3.y / (float)textureSize.y);
			Vector2 val6 = new Vector2((float)val4.x / (float)textureSize.x, (float)val4.y / (float)textureSize.y);
			val2.uv = new Vector2[4]
			{
				new Vector2(val5.x, val5.y),
				new Vector2(val5.x, val6.y),
				new Vector2(val6.x, val5.y),
				new Vector2(val6.x, val6.y)
			};
			return new TempChunkObject
			{
				mat = ((Renderer)quad.rend).sharedMaterial,
				mesh = val2,
				rot = rotation
			};
		}
		return null;
	}

	private bool CheckAdjacencyWithRotation(Adjacencies actual, Adjacencies required, out int rotation)
	{
		for (int i = 0; i < 4; i++)
		{
			if (CheckAdjacency(actual, required))
			{
				rotation = i;
				return true;
			}
			actual.RotateClockwise();
		}
		rotation = -1;
		return false;
	}

	private bool CheckAdjacency(Adjacencies actual, Adjacencies required)
	{
		if ((required.nw == RuleType.DontCare || actual.nw == required.nw) && (required.n == RuleType.DontCare || actual.n == required.n) && (required.ne == RuleType.DontCare || actual.ne == required.ne) && (required.w == RuleType.DontCare || actual.w == required.w) && (required.e == RuleType.DontCare || actual.e == required.e) && (required.sw == RuleType.DontCare || actual.sw == required.sw) && (required.s == RuleType.DontCare || actual.s == required.s))
		{
			if (required.se != RuleType.DontCare)
			{
				return actual.se == required.se;
			}
			return true;
		}
		return false;
	}

	public OverrideTile()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_044b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0450: Unknown result type (might be due to invalid IL or missing references)
		//IL_04aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_04af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0509: Unknown result type (might be due to invalid IL or missing references)
		//IL_050e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0568: Unknown result type (might be due to invalid IL or missing references)
		//IL_056d: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05da: Unknown result type (might be due to invalid IL or missing references)
	}
}
