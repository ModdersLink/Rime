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
	/// SportsBoidsNetworkNodeEntityData, declared in FC25, FC26, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Madden25, Madden26.<br/>
	/// </remarks>
	public interface ISportsBoidsNetworkNodeEntityData :
		IBoidsNetworkNodeEntityData
	{
		/// <remarks>
		/// IdleAnimPool: 'SwarmAnimationPool' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		ISwarmAnimationPool? IdleAnimPool
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SwitchDefaultAnimPool: 'SwarmAnimationPool' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		ISwarmAnimationPool? SwitchDefaultAnimPool
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Rotation: 'Float32' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 0.0 in FC25, FC26, Madden25.<br/>
		/// </remarks>
		float Rotation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProbabilityOfPausingHere: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float ProbabilityOfPausingHere
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxIdleTime: 'Float32' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 0.0 in FC25, FC26, Madden25.<br/>
		/// </remarks>
		float MaxIdleTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoidsNodeType: 'NodeType' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 2 in FC25, FC26, Madden25.<br/>
		/// </remarks>
		NodeType BoidsNodeType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinIdleTime: 'Float32' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 0.0 in FC25, FC26, Madden25.<br/>
		/// </remarks>
		float MinIdleTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RotateWhenEnteringIdle: 'Boolean' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: false in FC25, FC26, Madden25.<br/>
		/// </remarks>
		bool RotateWhenEnteringIdle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActivityNodes: 'ActivityNodeData[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<IActivityNodeData> ActivityNodes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsConditionSatisfied: 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: false in FC26.<br/>
		/// </remarks>
		bool IsConditionSatisfied
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerActivityOnExitNode: 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: true in FC26.<br/>
		/// </remarks>
		bool TriggerActivityOnExitNode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
