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
	/// AmbientAction, declared in Contact, DAI, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, Morrison.<br/>
	/// </remarks>
	public interface IAmbientAction :
		IDataContainerPolicyAsset,
		IAsset
	{
		/// <summary>
		/// The type of AmbientAction.Condition, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBoolProvider?: 'BoolProvider' from Contact, Morrison.<br/>
		/// IPlotConditionReference: 'PlotConditionReference' from DAI.<br/>
		/// </remarks>
		public union ConditionUnion(IBoolProvider?, IPlotConditionReference);

		/// <summary>
		/// The type of AmbientAction.MinTime, which differs between games.
		/// </summary>
		/// <remarks>
		/// float: 'Float32' from Contact.<br/>
		/// IFloatProvider?: 'FloatProvider' from Morrison.<br/>
		/// </remarks>
		public union MinTimeUnion(float, IFloatProvider?);

		/// <summary>
		/// The type of AmbientAction.MaxTime, which differs between games.
		/// </summary>
		/// <remarks>
		/// float: 'Float32' from Contact.<br/>
		/// IFloatProvider?: 'FloatProvider' from Morrison.<br/>
		/// </remarks>
		public union MaxTimeUnion(float, IFloatProvider?);

		/// <remarks>
		/// ActingRef: 'AmbientActingReference' in Contact, Morrison.<br/>
		/// Flags: none in Contact, Morrison.<br/>
		/// </remarks>
		IAmbientActingReference? ActingRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Condition: 'BoolProvider' in Contact, Morrison, 'PlotConditionReference' in DAI.<br/>
		/// Flags: none in Contact, DAI, Morrison.<br/>
		/// Default: { ConditionSchematic: null, ConditionType: 0, PlotFlagReference: { PlotFlagId: { Guid: "00000000-0000-0000-0000-000000000000" } }, DesiredValue: true } in DAI.<br/>
		/// </remarks>
		ConditionUnion Condition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinTime: 'Float32' in Contact, 'FloatProvider' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, none in Morrison.<br/>
		/// Default: 0.0 in Contact.<br/>
		/// </remarks>
		MinTimeUnion MinTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxTime: 'Float32' in Contact, 'FloatProvider' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, none in Morrison.<br/>
		/// Default: 0.0 in Contact.<br/>
		/// </remarks>
		MaxTimeUnion MaxTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MultiActor: 'MultiActorMode' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: 0 in Contact, Morrison.<br/>
		/// </remarks>
		MultiActorMode MultiActor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MultiActorRadius: 'Float32' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: 2.0 in Contact, Morrison.<br/>
		/// </remarks>
		float MultiActorRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MultiActorAliases: 'Int32[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<int> MultiActorAliases
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CSMStateRef: 'CSMStateReference' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ICSMStateReference? CSMStateRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SetBackDistance: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: -1.0 in DAI.<br/>
		/// </remarks>
		float SetBackDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowedStopDistance: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0.1 in DAI.<br/>
		/// </remarks>
		float AllowedStopDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PartnerSpecs: 'MultiActorPartnerSpec[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IMultiActorPartnerSpec?> PartnerSpecs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MasterActingRef: 'AmbientActingReference' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IAmbientActingReference? MasterActingRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActionComplete: 'BoolProvider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IBoolProvider? ActionComplete
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExitTime: 'FloatProvider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IFloatProvider? ExitTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxEnterTime: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 10.0 in Morrison.<br/>
		/// </remarks>
		float MaxEnterTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExitingSoonMargin: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 1.5 in Morrison.<br/>
		/// </remarks>
		float ExitingSoonMargin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxExitTime: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 10.0 in Morrison.<br/>
		/// </remarks>
		float MaxExitTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
