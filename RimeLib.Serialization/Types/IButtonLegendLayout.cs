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
	/// ButtonLegendLayout, declared in Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Morrison.<br/>
	/// </remarks>
	public interface IButtonLegendLayout :
		IDataContainer
	{
		/// <summary>
		/// The type of ButtonLegendLayout.Alignment, which differs between games.
		/// </summary>
		/// <remarks>
		/// ButtonLegendAlignment: 'ButtonLegendAlignment' from Contact.<br/>
		/// RimeHorizontalContentAlignment: 'RimeHorizontalContentAlignment' from Morrison.<br/>
		/// </remarks>
		public union AlignmentUnion(ButtonLegendAlignment, RimeHorizontalContentAlignment);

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
		/// Buttons: 'ButtonLegendButtonItem[]' in Contact, Morrison.<br/>
		/// Flags: none in Contact, Morrison.<br/>
		/// </remarks>
		IList<IButtonLegendButtonItem?> Buttons
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
