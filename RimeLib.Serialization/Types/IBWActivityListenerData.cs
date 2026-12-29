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
	/// BWActivityListenerData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IBWActivityListenerData :
		IBWActivityServerEntityData
	{
		/// <remarks>
		/// Key: 'CString' in Morrison.<br/>
		/// Flags: LayoutImmutable in Morrison.<br/>
		/// Default: "" in Morrison.<br/>
		/// </remarks>
		string Key
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoredTags: 'EntityTagList' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Tags: null } in Morrison.<br/>
		/// </remarks>
		IEntityTagList IgnoredTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActivityTags: 'EntityTagList' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Tags: null } in Morrison.<br/>
		/// </remarks>
		IEntityTagList ActivityTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExtraKey: 'CString' in Morrison.<br/>
		/// Flags: LayoutImmutable in Morrison.<br/>
		/// Default: "" in Morrison.<br/>
		/// </remarks>
		string ExtraKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Activity: 'BWActivityType' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 1783183328 in Morrison.<br/>
		/// </remarks>
		BWActivityType Activity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: true in Morrison.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
