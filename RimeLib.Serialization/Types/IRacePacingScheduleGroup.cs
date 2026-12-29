///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// RacePacingScheduleGroup, declared in Genesis, Jupiter, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Jupiter, Roboto.<br/>
	/// </remarks>
	public interface IRacePacingScheduleGroup :
		IPacingSchedule,
		IDataContainerPolicyAsset
	{
		/// <summary>
		/// The type of RacePacingScheduleGroup.TargetSchedule_1, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IVec3&gt;: 'Vec3[]' from Genesis, Jupiter.<br/>
		/// IList&lt;ICurveContainer&gt;: 'CurveContainer[]' from Roboto.<br/>
		/// </remarks>
		public union TargetSchedule_1Union(IList<IVec3>, IList<ICurveContainer>);

		/// <summary>
		/// The type of RacePacingScheduleGroup.SkillModifier_1, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IVec3&gt;: 'Vec3[]' from Genesis, Jupiter.<br/>
		/// IList&lt;ICurveContainer&gt;: 'CurveContainer[]' from Roboto.<br/>
		/// </remarks>
		public union SkillModifier_1Union(IList<IVec3>, IList<ICurveContainer>);

		/// <remarks>
		/// TargetSchedule_1: 'Vec3[]' in Genesis, Jupiter, 'CurveContainer[]' in Roboto.<br/>
		/// Flags: none in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		TargetSchedule_1Union TargetSchedule_1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_1: 'Vec3[]' in Genesis, Jupiter, 'CurveContainer[]' in Roboto.<br/>
		/// Flags: none in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		SkillModifier_1Union SkillModifier_1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_2_First: 'Vec3[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_2_First
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_2_First: 'Vec3[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_2_First
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_2_Second: 'Vec3[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_2_Second
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_2_Second: 'Vec3[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_2_Second
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_3_First: 'Vec3[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_3_First
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_3_First: 'Vec3[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_3_First
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_3_Second: 'Vec3[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_3_Second
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_3_Second: 'Vec3[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_3_Second
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_3_Third: 'Vec3[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_3_Third
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_3_Third: 'Vec3[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_3_Third
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_4_First: 'Vec3[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_4_First
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_4_First: 'Vec3[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_4_First
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_4_Second: 'Vec3[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_4_Second
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_4_Second: 'Vec3[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_4_Second
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_4_Third: 'Vec3[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_4_Third
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_4_Third: 'Vec3[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_4_Third
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_4_Fourth: 'Vec3[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_4_Fourth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_4_Fourth: 'Vec3[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_4_Fourth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_5_First: 'Vec3[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_5_First
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_5_First: 'Vec3[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_5_First
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_5_Second: 'Vec3[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_5_Second
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_5_Second: 'Vec3[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_5_Second
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_5_Third: 'Vec3[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_5_Third
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_5_Third: 'Vec3[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_5_Third
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_5_Fourth: 'Vec3[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_5_Fourth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_5_Fourth: 'Vec3[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_5_Fourth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_5_Fifth: 'Vec3[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_5_Fifth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_5_Fifth: 'Vec3[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_5_Fifth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_6_First: 'Vec3[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_6_First
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_6_First: 'Vec3[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_6_First
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_6_Second: 'Vec3[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_6_Second
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_6_Second: 'Vec3[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_6_Second
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_6_Third: 'Vec3[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_6_Third
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_6_Third: 'Vec3[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_6_Third
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_6_Fourth: 'Vec3[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_6_Fourth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_6_Fourth: 'Vec3[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_6_Fourth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_6_Fifth: 'Vec3[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_6_Fifth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_6_Fifth: 'Vec3[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_6_Fifth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_6_Sixth: 'Vec3[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_6_Sixth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_6_Sixth: 'Vec3[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_6_Sixth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_7_First: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_7_First
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_7_First: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_7_First
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_7_Second: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_7_Second
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_7_Second: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_7_Second
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_7_Third: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_7_Third
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_7_Third: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_7_Third
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_7_Fourth: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_7_Fourth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_7_Fourth: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_7_Fourth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_7_Fifth: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_7_Fifth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_7_Fifth: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_7_Fifth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_7_Sixth: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_7_Sixth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_7_Sixth: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_7_Sixth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_7_Seventh: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_7_Seventh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_7_Seventh: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_7_Seventh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_8_First: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_8_First
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_8_First: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_8_First
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_8_Second: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_8_Second
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_8_Second: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_8_Second
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_8_Third: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_8_Third
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_8_Third: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_8_Third
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_8_Fourth: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_8_Fourth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_8_Fourth: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_8_Fourth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_8_Fifth: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_8_Fifth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_8_Fifth: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_8_Fifth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_8_Sixth: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_8_Sixth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_8_Sixth: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_8_Sixth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_8_Seventh: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_8_Seventh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_8_Seventh: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_8_Seventh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_8_Eighth: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_8_Eighth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_8_Eighth: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_8_Eighth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_9_First: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_9_First
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_9_First: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_9_First
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_9_Second: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_9_Second
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_9_Second: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_9_Second
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_9_Third: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_9_Third
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_9_Third: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_9_Third
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_9_Fourth: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_9_Fourth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_9_Fourth: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_9_Fourth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_9_Fifth: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_9_Fifth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_9_Fifth: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_9_Fifth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_9_Sixth: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_9_Sixth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_9_Sixth: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_9_Sixth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_9_Seventh: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_9_Seventh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_9_Seventh: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_9_Seventh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_9_Eighth: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_9_Eighth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_9_Eighth: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_9_Eighth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_9_Ninth: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_9_Ninth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_9_Ninth: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_9_Ninth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_10_First: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_10_First
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_10_First: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_10_First
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_10_Second: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_10_Second
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_10_Second: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_10_Second
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_10_Third: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_10_Third
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_10_Third: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_10_Third
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_10_Fourth: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_10_Fourth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_10_Fourth: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_10_Fourth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_10_Fifth: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_10_Fifth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_10_Fifth: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_10_Fifth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_10_Sixth: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_10_Sixth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_10_Sixth: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_10_Sixth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_10_Seventh: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_10_Seventh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_10_Seventh: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_10_Seventh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_10_Eighth: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_10_Eighth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_10_Eighth: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_10_Eighth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_10_Ninth: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_10_Ninth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_10_Ninth: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_10_Ninth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_10_Tenth: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_10_Tenth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_10_Tenth: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_10_Tenth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_11_First: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_11_First
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_11_First: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_11_First
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_11_Second: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_11_Second
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_11_Second: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_11_Second
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_11_Third: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_11_Third
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_11_Third: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_11_Third
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_11_Fourth: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_11_Fourth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_11_Fourth: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_11_Fourth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_11_Fifth: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_11_Fifth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_11_Fifth: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_11_Fifth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_11_Sixth: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_11_Sixth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_11_Sixth: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_11_Sixth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_11_Seventh: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_11_Seventh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_11_Seventh: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_11_Seventh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_11_Eighth: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_11_Eighth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_11_Eighth: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_11_Eighth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_11_Ninth: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_11_Ninth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_11_Ninth: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_11_Ninth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_11_Tenth: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_11_Tenth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_11_Tenth: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_11_Tenth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_11_Eleventh: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> TargetSchedule_11_Eleventh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_11_Eleventh: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> SkillModifier_11_Eleventh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExtraTargetOffset: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.0 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float ExtraTargetOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetOffsetScale: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 1.0 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float TargetOffsetScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AiOnlyPacingMode: 'AiPacingMode' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 3 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		AiPacingMode AiOnlyPacingMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_6: 'CurveContainer[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<ICurveContainer> SkillModifier_6
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_9: 'CurveContainer[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<ICurveContainer> SkillModifier_9
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_4: 'CurveContainer[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<ICurveContainer> TargetSchedule_4
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_3: 'CurveContainer[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<ICurveContainer> TargetSchedule_3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_10: 'CurveContainer[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<ICurveContainer> SkillModifier_10
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_8: 'CurveContainer[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<ICurveContainer> SkillModifier_8
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_5: 'CurveContainer[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<ICurveContainer> SkillModifier_5
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_2: 'CurveContainer[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<ICurveContainer> TargetSchedule_2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_8: 'CurveContainer[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<ICurveContainer> TargetSchedule_8
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_11: 'CurveContainer[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<ICurveContainer> TargetSchedule_11
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_6: 'CurveContainer[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<ICurveContainer> TargetSchedule_6
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_5: 'CurveContainer[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<ICurveContainer> TargetSchedule_5
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_9: 'CurveContainer[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<ICurveContainer> TargetSchedule_9
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_4: 'CurveContainer[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<ICurveContainer> SkillModifier_4
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_7: 'CurveContainer[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<ICurveContainer> SkillModifier_7
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_3: 'CurveContainer[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<ICurveContainer> SkillModifier_3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_10: 'CurveContainer[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<ICurveContainer> TargetSchedule_10
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_2: 'CurveContainer[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<ICurveContainer> SkillModifier_2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSchedule_7: 'CurveContainer[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<ICurveContainer> TargetSchedule_7
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillModifier_11: 'CurveContainer[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<ICurveContainer> SkillModifier_11
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
