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
	/// ProgressionTreeNode, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Roboto.<br/>
	/// </remarks>
	public interface IProgressionTreeNode
	{
		/// <remarks>
		/// Children: 'ProgressionTreeNode[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<IProgressionTreeNode> Children
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NodeTag: 'UniqueTag' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IUniqueTag? NodeTag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
