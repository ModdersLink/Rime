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
	/// ButtonLegendButtonSourceItem, declared in Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact, Morrison.<br/>
	/// </remarks>
	public interface IButtonLegendButtonSourceItem
	{
		/// <summary>
		/// The type of ButtonLegendButtonSourceItem.Label, which differs between games.
		/// </summary>
		/// <remarks>
		/// ILocalizedStringReference: 'LocalizedStringReference' from Contact.<br/>
		/// IBWLocalizedStringReference: 'BWLocalizedStringReference' from Morrison.<br/>
		/// </remarks>
		public union LabelUnion(ILocalizedStringReference, IBWLocalizedStringReference);

		/// <remarks>
		/// InputConcepts: 'Int32[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<int> InputConcepts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Label: 'LocalizedStringReference' in Contact, 'BWLocalizedStringReference' in Morrison.<br/>
		/// Flags: Blittable in Contact, Morrison.<br/>
		/// Default: { StringId: 0 } in Contact, Morrison.<br/>
		/// </remarks>
		LabelUnion Label
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Highlighted: 'Boolean' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: false in Contact, Morrison.<br/>
		/// </remarks>
		bool Highlighted
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Disabled: 'Boolean' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: false in Contact, Morrison.<br/>
		/// </remarks>
		bool Disabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Identifier: 'CString' in Morrison.<br/>
		/// Flags: LayoutImmutable in Morrison.<br/>
		/// Default: "" in Morrison.<br/>
		/// </remarks>
		string Identifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequiresHold: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool RequiresHold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
