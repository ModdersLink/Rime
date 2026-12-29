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
	/// GemLayoutDeclarationAsset, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IGemLayoutDeclarationAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// LayoutNodes: 'GemLayoutNode[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IGemLayoutNode> LayoutNodes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsNetworkedResource: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable | Homogeneous in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool IsNetworkedResource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
