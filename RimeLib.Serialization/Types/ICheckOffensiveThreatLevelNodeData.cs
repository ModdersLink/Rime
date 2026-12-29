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
	/// CheckOffensiveThreatLevelNodeData, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface ICheckOffensiveThreatLevelNodeData :
		IFootballAttributeNodeData
	{
		/// <summary>
		/// The type of CheckOffensiveThreatLevelNodeData.ThreatLevel, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Madden25.<br/>
		/// float: 'Float32' from Madden26.<br/>
		/// </remarks>
		public union ThreatLevelUnion(int, float);

		/// <remarks>
		/// ThreatLevel: 'Int32' in Madden25, 'Float32' in Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// </remarks>
		ThreatLevelUnion ThreatLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Comparison: 'BtComparisonType' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// </remarks>
		BtComparisonType Comparison
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThreatGroup: 'BtOffensiveThreatGroup' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// </remarks>
		BtOffensiveThreatGroup ThreatGroup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OffPlayer: 'BTBlackboardValueData' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IBTBlackboardValueData OffPlayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
