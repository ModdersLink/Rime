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
	/// MeshComputeParameterSwishAsset, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// Default of MeshComputeParameter.ParameterType: 1 in Madden25.<br/>
	/// </remarks>
	public interface IMeshComputeParameterSwishAsset :
		IMeshComputeParameter
	{
		/// <remarks>
		/// ParameterValue: 'SwishAsset' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		ISwishAsset? ParameterValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NodeResource: 'ResourceRef' in Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in Madden25, none in Madden26.<br/>
		/// </remarks>
		ResourceRef NodeResource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
