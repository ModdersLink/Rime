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
	/// EATActionTreeData, declared in Beyond, Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IEATActionTreeData :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Root: 'EATBranch' in Beyond, Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IEATBranch? Root
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Subtrees: 'EATActionTreeData[]' in Beyond, Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<IEATActionTreeData?> Subtrees
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
