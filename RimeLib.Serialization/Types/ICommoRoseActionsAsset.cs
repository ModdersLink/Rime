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
	/// CommoRoseActionsAsset, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface ICommoRoseActionsAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// CategoryExpressionGraphs: 'CategoryExpressionGraphs[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<ICategoryExpressionGraphs> CategoryExpressionGraphs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Actions: 'CommoRoseAction[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<ICommoRoseAction?> Actions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
