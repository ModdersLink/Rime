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
	/// RuntimeTextureOverridePolicyData, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC26.<br/>
	/// </remarks>
	public interface IRuntimeTextureOverridePolicyData
	{
		/// <remarks>
		/// overrideData: 'RuntimeStreamingContextData[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<IRuntimeStreamingContextData> overrideData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Mode: 'RuntimeTextureOverridePolicyEnum' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		RuntimeTextureOverridePolicyEnum Mode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
