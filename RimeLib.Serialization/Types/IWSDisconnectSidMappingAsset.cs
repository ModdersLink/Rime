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
	/// WSDisconnectSidMappingAsset, declared in Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Whiteshark.<br/>
	/// </remarks>
	public interface IWSDisconnectSidMappingAsset :
		IAsset
	{
		/// <remarks>
		/// Mappings: 'WSDisconnectSidMapping[]' in Whiteshark.<br/>
		/// Flags: none in Whiteshark.<br/>
		/// </remarks>
		IList<IWSDisconnectSidMapping> Mappings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
