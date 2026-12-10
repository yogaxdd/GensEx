using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
[CreateAssetMenu(fileName = "SmartTile", menuName = "3D Tile/Smart Tile", order = 1)]
public class SmartTile : TileType
{
	[SerializeField]
	public List<Rule> rules = new List<Rule>
	{
		new Rule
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
			rotate = false
		},
		new Rule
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
			rotate = true
		},
		new Rule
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
			rotate = true
		},
		new Rule
		{
			label = "Peninsula",
			adjacencies = new Adjacencies
			{
				n = RuleType.No,
				w = RuleType.No,
				e = RuleType.Yes,
				s = RuleType.No
			},
			rotate = true
		},
		new Rule
		{
			label = "Island",
			adjacencies = new Adjacencies
			{
				n = RuleType.No,
				w = RuleType.No,
				e = RuleType.No,
				s = RuleType.No
			},
			rotate = false
		},
		new Rule
		{
			label = "Isthmus",
			adjacencies = new Adjacencies
			{
				n = RuleType.No,
				w = RuleType.Yes,
				e = RuleType.Yes,
				s = RuleType.No
			},
			rotate = true
		},
		new Rule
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
			rotate = true
		},
		new Rule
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
			rotate = true
		},
		new Rule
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
			rotate = true
		},
		new Rule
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
			rotate = true
		},
		new Rule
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
			rotate = true
		},
		new Rule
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
			rotate = true
		},
		new Rule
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
			rotate = true
		},
		new Rule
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
			rotate = true
		},
		new Rule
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
			rotate = false
		}
	};

	public TempChunkObject GetObject(Adjacencies adj, Vector3 worldPos)
	{
		int rotation = 0;
		Rule rule = null;
		if (SkipRender(adj))
		{
			return null;
		}
		foreach (Rule rule2 in rules)
		{
			bool flag = false;
			if ((!rule2.rotate) ? CheckAdjacency(adj, rule2.adjacencies) : CheckAdjacencyWithRotation(adj, rule2.adjacencies, out rotation))
			{
				rule = rule2;
				break;
			}
		}
		if (rule != null && Object.op_Implicit((Object)(object)rule.tileChunkData))
		{
			return new TempChunkObject
			{
				mat = ((Renderer)rule.tileChunkData.rend).sharedMaterial,
				mesh = rule.tileChunkData.meshFilter.sharedMesh,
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
		if ((required.nw == RuleType.DontCare || actual.nw == required.nw) && (required.n == RuleType.DontCare || actual.n == required.n) && (required.ne == RuleType.DontCare || actual.ne == required.ne) && (required.w == RuleType.DontCare || actual.w == required.w) && (required.e == RuleType.DontCare || actual.e == required.e) && (required.sw == RuleType.DontCare || actual.sw == required.sw) && (required.s == RuleType.DontCare || actual.s == required.s) && (required.se == RuleType.DontCare || actual.se == required.se) && (required.above == RuleType.DontCare || actual.above == required.above) && (required.a_nw == RuleType.DontCare || actual.a_nw == required.a_nw) && (required.a_n == RuleType.DontCare || actual.a_n == required.a_n) && (required.a_ne == RuleType.DontCare || actual.a_ne == required.a_ne) && (required.a_w == RuleType.DontCare || actual.a_w == required.a_w) && (required.a_e == RuleType.DontCare || actual.a_e == required.a_e) && (required.a_sw == RuleType.DontCare || actual.a_sw == required.a_sw) && (required.a_s == RuleType.DontCare || actual.a_s == required.a_s) && (required.a_se == RuleType.DontCare || actual.a_se == required.a_se) && (required.below == RuleType.DontCare || actual.below == required.below) && (required.b_nw == RuleType.DontCare || actual.b_nw == required.b_nw) && (required.b_n == RuleType.DontCare || actual.b_n == required.b_n) && (required.b_ne == RuleType.DontCare || actual.b_ne == required.b_ne) && (required.b_w == RuleType.DontCare || actual.b_w == required.b_w) && (required.b_e == RuleType.DontCare || actual.b_e == required.b_e) && (required.b_sw == RuleType.DontCare || actual.b_sw == required.b_sw) && (required.b_s == RuleType.DontCare || actual.b_s == required.b_s))
		{
			if (required.b_se != RuleType.DontCare)
			{
				return actual.b_se == required.b_se;
			}
			return true;
		}
		return false;
	}

	private bool SkipRender(Adjacencies adj)
	{
		if (adj.n == RuleType.Yes && adj.s == RuleType.Yes && adj.e == RuleType.Yes && adj.w == RuleType.Yes && adj.nw == RuleType.Yes && adj.ne == RuleType.Yes && adj.sw == RuleType.Yes && adj.se == RuleType.Yes && adj.above == RuleType.Yes && adj.a_ne == RuleType.Yes && adj.a_n == RuleType.Yes && adj.a_nw == RuleType.Yes && adj.a_e == RuleType.Yes && adj.a_w == RuleType.Yes && adj.a_se == RuleType.Yes && adj.a_s == RuleType.Yes)
		{
			return adj.sw == RuleType.Yes;
		}
		return false;
	}
}
