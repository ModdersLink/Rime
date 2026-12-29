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
	/// DirectorFogEntityData, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IDirectorFogEntityData :
		ISpatialEntityData
	{
		/// <remarks>
		/// EasyTags: 'FogBehaviorTagList' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { Tags: null } in Beyond.<br/>
		/// </remarks>
		IFogBehaviorTagList EasyTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EventHashes: 'UInt32[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<uint> EventHashes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
