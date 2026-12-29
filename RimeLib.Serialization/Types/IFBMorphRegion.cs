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
	/// FBMorphRegion, declared in Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Madden26.<br/>
	/// </remarks>
	public interface IFBMorphRegion
	{
		/// <remarks>
		/// RegionName: 'CString' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// Default: "" in Madden26.<br/>
		/// </remarks>
		string RegionName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Weights: 'FBMorphRegionVertex[]' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IList<IFBMorphRegionVertex> Weights
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
