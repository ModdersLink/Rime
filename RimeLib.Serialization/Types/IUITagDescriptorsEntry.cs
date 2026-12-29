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
	/// UITagDescriptorsEntry, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IUITagDescriptorsEntry :
		IDataContainer
	{
		/// <remarks>
		/// Desc: 'UITagDescriptors' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IUITagDescriptors? Desc
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tag: 'EntityTag' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { Hash: 0, ReferenceCount: 0 } in Morrison.<br/>
		/// </remarks>
		IEntityTag Tag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
