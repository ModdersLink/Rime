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
	/// ItemGrantedResponseDto, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IItemGrantedResponseDto :
		IDataContainer
	{
		/// <remarks>
		/// generatedActivityResult: 'UserActivityResponseDto' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IUserActivityResponseDto? generatedActivityResult
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// items: 'ItemDto[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IItemDto?> items
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// definitions: 'ItemDefinitionDto[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IItemDefinitionDto?> definitions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
