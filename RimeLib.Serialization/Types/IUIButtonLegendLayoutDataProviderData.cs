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
	/// UIButtonLegendLayoutDataProviderData, declared in Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Morrison.<br/>
	/// </remarks>
	public interface IUIButtonLegendLayoutDataProviderData :
		IEntityData
	{
		/// <summary>
		/// The type of UIButtonLegendLayoutDataProviderData.Alignment, which differs between games.
		/// </summary>
		/// <remarks>
		/// ButtonLegendAlignment: 'ButtonLegendAlignment' from Contact.<br/>
		/// RimeHorizontalContentAlignment: 'RimeHorizontalContentAlignment' from Morrison.<br/>
		/// </remarks>
		public union AlignmentUnion(ButtonLegendAlignment, RimeHorizontalContentAlignment);

		/// <remarks>
		/// Realm: 'Realm' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: 0 in Contact, Morrison.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Alignment: 'ButtonLegendAlignment' in Contact, 'RimeHorizontalContentAlignment' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: 0 in Contact, Morrison.<br/>
		/// </remarks>
		AlignmentUnion Alignment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Items: 'ButtonLegendButtonSourceItem[]' in Contact, Morrison.<br/>
		/// Flags: none in Contact, Morrison.<br/>
		/// </remarks>
		IList<IButtonLegendButtonSourceItem> Items
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Mappings: 'UIButtonLegendActionMappings' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IUIButtonLegendActionMappings? Mappings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseUpdateEvent: 'Boolean' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: false in Contact, Morrison.<br/>
		/// </remarks>
		bool UseUpdateEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
