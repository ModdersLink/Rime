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
	/// PamEchoCustomizationDefinitionsMeta, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Pamplona.<br/>
	/// </remarks>
	public interface IPamEchoCustomizationDefinitionsMeta :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// PamEchoCustomizations: 'PamEchoCustomizationData[]' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IList<IPamEchoCustomizationData> PamEchoCustomizations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
