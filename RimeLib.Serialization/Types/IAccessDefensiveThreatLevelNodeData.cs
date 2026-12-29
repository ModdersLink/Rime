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
	/// AccessDefensiveThreatLevelNodeData, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IAccessDefensiveThreatLevelNodeData :
		IFootballAttributeNodeData
	{
		/// <summary>
		/// The type of AccessDefensiveThreatLevelNodeData.ThreatLevel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBTBlackboardValueData: 'BTBlackboardValueData' from Madden25.<br/>
		/// float: 'Float32' from Madden26.<br/>
		/// </remarks>
		public union ThreatLevelUnion(IBTBlackboardValueData, float);

		/// <remarks>
		/// ThreatLevel: 'BTBlackboardValueData' in Madden25, 'Float32' in Madden26.<br/>
		/// Flags: none in Madden25, Blittable in Madden26.<br/>
		/// </remarks>
		ThreatLevelUnion ThreatLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReadWrite: 'BtReadWrite' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// </remarks>
		BtReadWrite ReadWrite
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThreatGroup: 'BtDefensiveThreatGroup' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// </remarks>
		BtDefensiveThreatGroup ThreatGroup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefPlayer: 'BTBlackboardValueData' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IBTBlackboardValueData DefPlayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
