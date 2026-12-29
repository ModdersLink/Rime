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
	/// WSInputConfigurationAsset, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// </remarks>
	public interface IWSInputConfigurationAsset :
		IInputConfigurationAsset
	{
		/// <remarks>
		/// InputConceptFilters: 'InputConceptFilter[]' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IList<IInputConceptFilter?> InputConceptFilters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
