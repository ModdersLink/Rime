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
	/// StateMachineExpressionFeatureAssetBase, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IStateMachineExpressionFeatureAssetBase :
		ISyncedStateListDescriptorProvider
	{
		/// <remarks>
		/// StateMachineDeclaration: 'StateMachineDeclaration' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IStateMachineDeclaration? StateMachineDeclaration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StateExpressions: 'StateExpressionFunction[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IStateExpressionFunction> StateExpressions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
