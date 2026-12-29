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
	/// AntShaderDriverMappings, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IAntShaderDriverMappings :
		IAsset
	{
		/// <remarks>
		/// Mappings: 'AntShaderDriverMapping[]' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IList<IAntShaderDriverMapping?> Mappings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
