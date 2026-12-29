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
	/// MECraftingProgressionRootNode, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IMECraftingProgressionRootNode :
		IMECraftingProgressionNode
	{
		/// <remarks>
		/// ResourceItemHash: 'UInt32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		uint ResourceItemHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EntryNode: 'MECraftingProgressionTreeNode' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IMECraftingProgressionTreeNode? EntryNode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
