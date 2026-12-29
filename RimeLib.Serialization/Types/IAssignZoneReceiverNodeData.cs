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
	/// AssignZoneReceiverNodeData, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IAssignZoneReceiverNodeData :
		IFootballTaskNodeData
	{
		/// <summary>
		/// The type of AssignZoneReceiverNodeData.MaxXDistFromLOS, which differs between games.
		/// </summary>
		/// <remarks>
		/// float: 'Float32' from Madden25.<br/>
		/// IBTBlackboardValueData: 'BTBlackboardValueData' from Madden26.<br/>
		/// </remarks>
		public union MaxXDistFromLOSUnion(float, IBTBlackboardValueData);

		/// <summary>
		/// The type of AssignZoneReceiverNodeData.MinYDistFromLOS, which differs between games.
		/// </summary>
		/// <remarks>
		/// float: 'Float32' from Madden25.<br/>
		/// IBTBlackboardValueData: 'BTBlackboardValueData' from Madden26.<br/>
		/// </remarks>
		public union MinYDistFromLOSUnion(float, IBTBlackboardValueData);

		/// <summary>
		/// The type of AssignZoneReceiverNodeData.MinXDistFromLOS, which differs between games.
		/// </summary>
		/// <remarks>
		/// float: 'Float32' from Madden25.<br/>
		/// IBTBlackboardValueData: 'BTBlackboardValueData' from Madden26.<br/>
		/// </remarks>
		public union MinXDistFromLOSUnion(float, IBTBlackboardValueData);

		/// <summary>
		/// The type of AssignZoneReceiverNodeData.MaxYDistFromLOS, which differs between games.
		/// </summary>
		/// <remarks>
		/// float: 'Float32' from Madden25.<br/>
		/// IBTBlackboardValueData: 'BTBlackboardValueData' from Madden26.<br/>
		/// </remarks>
		public union MaxYDistFromLOSUnion(float, IBTBlackboardValueData);

		/// <remarks>
		/// RouteDirection: 'BtRouteDirection' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// </remarks>
		BtRouteDirection RouteDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReceiverSide: 'BlackboardReceiverSide' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// </remarks>
		BlackboardReceiverSide ReceiverSide
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputReceiver: 'BTBlackboardValueData' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IBTBlackboardValueData OutputReceiver
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxXDistFromLOS: 'Float32' in Madden25, 'BTBlackboardValueData' in Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, none in Madden26.<br/>
		/// </remarks>
		MaxXDistFromLOSUnion MaxXDistFromLOS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinYDistFromLOS: 'Float32' in Madden25, 'BTBlackboardValueData' in Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, none in Madden26.<br/>
		/// </remarks>
		MinYDistFromLOSUnion MinYDistFromLOS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowSnoopingMaxYDistFromLOS: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// </remarks>
		float AllowSnoopingMaxYDistFromLOS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZonePriority: 'BlackboardZonePriority' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// </remarks>
		BlackboardZonePriority ZonePriority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ManCoveragePriority: 'BtManCoveragePriority' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// </remarks>
		BtManCoveragePriority ManCoveragePriority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZonePriorityIndex: 'Int32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// </remarks>
		int ZonePriorityIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinXDistFromLOS: 'Float32' in Madden25, 'BTBlackboardValueData' in Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, none in Madden26.<br/>
		/// </remarks>
		MinXDistFromLOSUnion MinXDistFromLOS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxYDistFromLOS: 'Float32' in Madden25, 'BTBlackboardValueData' in Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, none in Madden26.<br/>
		/// </remarks>
		MaxYDistFromLOSUnion MaxYDistFromLOS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InVisionRequired: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// </remarks>
		bool InVisionRequired
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InZoneRequired: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// </remarks>
		bool InZoneRequired
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
