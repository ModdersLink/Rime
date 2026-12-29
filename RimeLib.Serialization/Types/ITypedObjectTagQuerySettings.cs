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
	/// TypedObjectTagQuerySettings, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface ITypedObjectTagQuerySettings
	{
		/// <summary>
		/// The type of TypedObjectTagQuerySettings.TypeTags, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IDiceUIWorldIconTypeTag?&gt;: 'DiceUIWorldIconTypeTag[]' from Glacier.<br/>
		/// IList&lt;ITypeTagInfo&gt;: 'TypeTagInfo[]' from Kingston.<br/>
		/// </remarks>
		public union TypeTagsUnion(IList<IDiceUIWorldIconTypeTag?>, IList<ITypeTagInfo>);

		/// <remarks>
		/// TypeTags: 'DiceUIWorldIconTypeTag[]' in Glacier, 'TypeTagInfo[]' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		TypeTagsUnion TypeTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x08f74191: '_type_0x1bb604be[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<I_type_0x1bb604be> _field_0x08f74191
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxNumber: 'Int32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: -1 in Glacier, Kingston.<br/>
		/// </remarks>
		int MaxNumber
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreHeight: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool IgnoreHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x19c16510: 'CString[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<string> _field_0x19c16510
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxDistance: 'Int32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: -1 in Kingston.<br/>
		/// </remarks>
		int MaxDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
