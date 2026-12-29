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
	/// RayElementAsset, declared in FC25, FC26, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IRayElementAsset :
		IElementAsset
	{
		/// <summary>
		/// The type of RayElementAsset.Ray, which differs between games.
		/// </summary>
		/// <remarks>
		/// Void: 'Void' from FC25.<br/>
		/// IRayAsset?: 'RayAsset' from FC26, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		public union RayUnion(Void, IRayAsset?);

		/// <remarks>
		/// Ray: 'Void' in FC25, 'RayAsset' in FC26, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		RayUnion Ray
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TemplateId: 'JointMapTemplateIDAsset' in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IJointMapTemplateIDAsset? TemplateId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// raY: 'RayAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IRayAsset? raY
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
