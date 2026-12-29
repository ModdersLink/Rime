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
	/// SavedInputStorageSettings, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26.<br/>
	/// </remarks>
	public interface ISavedInputStorageSettings :
		ISystemSettings
	{
		/// <remarks>
		/// Codec: 'SavedInputCompressionCodec' in FC26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		SavedInputCompressionCodec Codec
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
