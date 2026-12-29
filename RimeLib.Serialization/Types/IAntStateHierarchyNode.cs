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
	/// AntStateHierarchyNode, declared in Contact, DAI, Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact, DAI, Incom, Walrus.<br/>
	/// </remarks>
	public interface IAntStateHierarchyNode
	{
		/// <remarks>
		/// StateAsset: 'AntStateAsset' in Contact, DAI, Incom, Walrus.<br/>
		/// Flags: none in Contact, DAI, Incom, Walrus.<br/>
		/// </remarks>
		IAntStateAsset? StateAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChildCount: 'UInt16' in Contact, DAI, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Incom, Walrus.<br/>
		/// Default: 0 in Contact, DAI, Incom, Walrus.<br/>
		/// </remarks>
		ushort ChildCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FirstChildIndex: 'UInt16' in Contact, DAI, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Incom, Walrus.<br/>
		/// Default: 0 in Contact, DAI, Incom, Walrus.<br/>
		/// </remarks>
		ushort FirstChildIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
