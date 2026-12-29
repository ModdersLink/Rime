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
	/// FollowerSkillPersistentKeyCache, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IFollowerSkillPersistentKeyCache :
		ISkillPersistentKeyCache
	{
		/// <remarks>
		/// ActiveSkillHashes: 'UInt32[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<uint> ActiveSkillHashes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
