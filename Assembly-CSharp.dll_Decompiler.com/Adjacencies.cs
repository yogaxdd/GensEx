using System;

[Serializable]
public class Adjacencies
{
	public RuleType n = RuleType.DontCare;

	public RuleType e = RuleType.DontCare;

	public RuleType s = RuleType.DontCare;

	public RuleType w = RuleType.DontCare;

	public RuleType nw = RuleType.DontCare;

	public RuleType ne = RuleType.DontCare;

	public RuleType se = RuleType.DontCare;

	public RuleType sw = RuleType.DontCare;

	public RuleType above = RuleType.DontCare;

	public RuleType a_nw = RuleType.DontCare;

	public RuleType a_n = RuleType.DontCare;

	public RuleType a_ne = RuleType.DontCare;

	public RuleType a_w = RuleType.DontCare;

	public RuleType a_e = RuleType.DontCare;

	public RuleType a_sw = RuleType.DontCare;

	public RuleType a_s = RuleType.DontCare;

	public RuleType a_se = RuleType.DontCare;

	public RuleType below = RuleType.DontCare;

	public RuleType b_nw = RuleType.DontCare;

	public RuleType b_n = RuleType.DontCare;

	public RuleType b_ne = RuleType.DontCare;

	public RuleType b_w = RuleType.DontCare;

	public RuleType b_e = RuleType.DontCare;

	public RuleType b_sw = RuleType.DontCare;

	public RuleType b_s = RuleType.DontCare;

	public RuleType b_se = RuleType.DontCare;

	public void RotateClockwise()
	{
		RuleType ruleType = nw;
		nw = sw;
		sw = se;
		se = ne;
		ne = ruleType;
		ruleType = n;
		n = w;
		w = s;
		s = e;
		e = ruleType;
		ruleType = a_nw;
		a_nw = a_sw;
		a_sw = a_se;
		a_se = a_ne;
		a_ne = ruleType;
		ruleType = a_n;
		a_n = a_w;
		a_w = a_s;
		a_s = a_e;
		a_e = ruleType;
		ruleType = b_nw;
		b_nw = b_sw;
		b_sw = b_se;
		b_se = b_ne;
		b_ne = ruleType;
		ruleType = b_n;
		b_n = b_w;
		b_w = b_s;
		b_s = b_e;
		b_e = ruleType;
	}
}
