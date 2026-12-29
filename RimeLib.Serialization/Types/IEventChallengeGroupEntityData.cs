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
	/// EventChallengeGroupEntityData, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Roboto.<br/>
	/// </remarks>
	public interface IEventChallengeGroupEntityData :
		IEntityData
	{
		/// <remarks>
		/// RankCount: 'Int32' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 1 in Roboto.<br/>
		/// </remarks>
		int RankCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputPropertyHashes: 'UInt32[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<uint> InputPropertyHashes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChallengeDefinition: 'EventChallengeDefinition' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IEventChallengeDefinition? ChallengeDefinition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
